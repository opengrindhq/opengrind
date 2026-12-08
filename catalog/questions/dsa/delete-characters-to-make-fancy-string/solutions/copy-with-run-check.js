function makeFancyString(s) {
  const out = [];
  for (const ch of s) {
    const k = out.length;
    if (k >= 2 && out[k - 1] === ch && out[k - 2] === ch) {
      continue;
    }
    out.push(ch);
  }
  return out.join("");
}
