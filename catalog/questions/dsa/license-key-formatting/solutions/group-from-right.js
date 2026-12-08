function licenseKeyFormatting(s, k) {
  const key = s.replace(/-/g, "").toUpperCase();
  const groups = [];
  for (let end = key.length; end > 0; end -= k) {
    groups.push(key.slice(Math.max(0, end - k), end));
  }
  return groups.reverse().join("-");
}
