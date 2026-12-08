function powerfulIntegers(x, y, bound) {
  const powers = (base) => {
    const out = [];
    for (let p = 1; p <= bound; p *= base) {
      out.push(p);
      if (base === 1) break;
    }
    return out;
  };
  const found = new Set();
  for (const a of powers(x)) {
    for (const b of powers(y)) {
      if (a + b <= bound) found.add(a + b);
    }
  }
  return [...found];
}
