function licenseKeyFormatting(s, k) {
  let key = s.replace(/-/g, "").toUpperCase();
  let pos = key.length - k;
  while (pos > 0) {
    key = key.slice(0, pos) + "-" + key.slice(pos); // builds a new string
    pos -= k;
  }
  return key;
}
