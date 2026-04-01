/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Views/**/*.cshtml",
    "./wwwroot/**/*.js"
  ],
  theme: {
    extend: {
      colors: {
        primary:   { DEFAULT: '#1a56db', light: '#3f83f8', dark: '#1e429f' },
        secondary: { DEFAULT: '#6b7280' },
        success:   { DEFAULT: '#057a55' },
        danger:    { DEFAULT: '#c81e1e' },
        warning:   { DEFAULT: '#c27803' },
        sidebar:   { DEFAULT: '#0f172a', hover: '#1e293b' },
      },
      fontFamily: {
        sans: ['"Plus Jakarta Sans"', 'sans-serif'],
        mono: ['"JetBrains Mono"', 'monospace'],
      },
    },
  },
  plugins: [
    require('@tailwindcss/forms'),
    require('@tailwindcss/typography'),
  ],
}
