function licenseKeyFormatting(s, k) {
  const key = s.replace(/-/g, "").toUpperCase();
  const groups = [];
  let end = key.length; // how many characters are still uncut
  while (end > 0) {
    const start = Math.max(0, end - k); // the last cut may reach past the front
    const block = key.slice(start, end);
    groups.push(block);
    end -= k;
  }
  return groups.reverse().join("-");
}
