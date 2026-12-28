function smallestBeautifulString(s, k) {
  const t = Array.from(s, (ch) => ch.charCodeAt(0) - 97);
  const n = t.length;
  // The last position that can take a later letter keeps the most of s, so it is the one to change.
  for (let i = n - 1; i >= 0; i--) {
    const old = t[i];
    const oneBack = i >= 1 ? t[i - 1] : -1;
    const twoBack = i >= 2 ? t[i - 2] : -1;
    for (let c = old + 1; c < k; c++) {
      if (c !== oneBack && c !== twoBack) {
        t[i] = c;
        for (let j = i + 1; j < n; j++) {
          const prevOne = t[j - 1];
          const prevTwo = j >= 2 ? t[j - 2] : -1;
          // At most two letters are ruled out and k >= 4, so this always finds one.
          for (let d = 0; d < k; d++) {
            if (d !== prevOne && d !== prevTwo) {
              t[j] = d;
              break;
            }
          }
        }
        return t.map((x) => String.fromCharCode(97 + x)).join("");
      }
    }
  }
  return "";
}
