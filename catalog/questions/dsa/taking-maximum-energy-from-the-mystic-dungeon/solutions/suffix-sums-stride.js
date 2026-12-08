function maximumEnergy(energy, k) {
  const totals = energy.slice();
  for (let i = energy.length - k - 1; i >= 0; i--) {
    totals[i] += totals[i + k];
  }
  let best = totals[0];
  for (const t of totals) {
    if (t > best) best = t;
  }
  return best;
}
