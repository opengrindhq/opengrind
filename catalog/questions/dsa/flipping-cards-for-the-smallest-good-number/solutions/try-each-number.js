function smallestGoodNumber(fronts, backs) {
  let best = 0;
  for (let i = 0; i < fronts.length; i++)
    for (const v of [fronts[i], backs[i]]) {
      // Lay every card that has v with v face down, and read what faces up.
      const up = fronts.map((front, k) => (front === v ? backs[k] : front));
      if (!up.includes(v) && (best === 0 || v < best)) best = v;
    }
  return best;
}
