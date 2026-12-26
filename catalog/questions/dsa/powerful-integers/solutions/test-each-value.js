function powerfulIntegers(x, y, bound) {
  const powers = (base) => {
    const out = [];
    for (let p = 1; p <= bound; p *= base) {
      out.push(p);
      if (base === 1) break;
    }
    return out;
  };
  const px = powers(x), py = powers(y);
  const lookup = new Set(py);
  const found = [];
  for (let v = 1; v <= bound; v++) {
    for (const a of px) {
      const rest = v - a;
      if (lookup.has(rest)) {
        found.push(v);
        break;
      }
    }
  }
  return found;
}
