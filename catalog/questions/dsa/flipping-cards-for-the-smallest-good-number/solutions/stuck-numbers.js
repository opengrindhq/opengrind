function smallestGoodNumber(fronts, backs) {
  // A number printed on both sides of one card faces up whatever we do, so it can never be good.
  const stuck = new Set();
  for (let i = 0; i < fronts.length; i++)
    if (fronts[i] === backs[i]) stuck.add(fronts[i]);

  let best = 0;
  for (let i = 0; i < fronts.length; i++)
    for (const v of [fronts[i], backs[i]])
      if (!stuck.has(v) && (best === 0 || v < best)) best = v;
  return best;
}
