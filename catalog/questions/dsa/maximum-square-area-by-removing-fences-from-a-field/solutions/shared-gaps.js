function maximizeSquareArea(m, n, h_fences, v_fences) {
  const gaps = (lines) => {
    const out = new Set();
    for (const a of lines) for (const b of lines) if (b > a) out.add(b - a);
    return out;
  };
  const hGaps = gaps([1, m, ...h_fences]);
  const vGaps = gaps([1, n, ...v_fences]);
  let best = -1;
  for (const d of hGaps) if (vGaps.has(d) && d > best) best = d;
  if (best < 0) return -1;
  return Number((BigInt(best) * BigInt(best)) % 1000000007n);
}
