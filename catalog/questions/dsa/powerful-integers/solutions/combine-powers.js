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
  const found = new Set();
  for (const a of px) {
    for (const b of py) {
      const total = a + b;
      if (total <= bound) found.add(total);
    }
  }
  return [...found];
}
