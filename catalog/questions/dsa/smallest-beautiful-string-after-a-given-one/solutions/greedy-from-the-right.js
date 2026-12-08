function smallestBeautifulString(s, k) {
  const t = Array.from(s, (ch) => ch.charCodeAt(0) - 97);
  const n = t.length;
  for (let i = n - 1; i >= 0; i--) {
    for (let c = t[i] + 1; c < k; c++) {
      if ((i >= 1 && c === t[i - 1]) || (i >= 2 && c === t[i - 2])) continue;
      t[i] = c;
      for (let j = i + 1; j < n; j++) {
        for (let d = 0; d < k; d++) {
          if (d !== t[j - 1] && (j < 2 || d !== t[j - 2])) {
            t[j] = d;
            break;
          }
        }
      }
      return t.map((x) => String.fromCharCode(97 + x)).join("");
    }
  }
  return "";
}
