import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ThemeService {
  theme = signal<"light" | "dark" | "auto">(
    (localStorage.getItem("theme") as "light" | "dark" | "auto") ?? "auto"
  );

  setTheme(newTheme: "light" | "dark" | "auto") {
    this.theme.set(newTheme);
    localStorage.setItem("theme", newTheme);
    this.applyTheme();
  }

  applyTheme() {
    const html = document.documentElement; // la etiqueta <html>
    if (this.theme() === "auto") {
      html.removeAttribute("data-theme");
    } else {
      html.setAttribute("data-theme", this.theme());
    }
  }

 visibleTheme(): "light" | "dark" {
    if (this.theme() === "auto") {
      const computerIsDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
      return computerIsDark ? "dark" : "light";
    } else {
      return this.theme() as "light" | "dark";
    }
  }

  constructor() {
    this.applyTheme();
  }
}
