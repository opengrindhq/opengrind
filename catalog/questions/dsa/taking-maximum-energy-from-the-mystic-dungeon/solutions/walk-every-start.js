function maximumEnergy(energy, k) {
  let best = -Infinity;
  for (let start = 0; start < energy.length; start++) {
    let total = 0;
    for (let pos = start; pos < energy.length; pos += k) {
      total += energy[pos];
    }
    if (total > best) best = total;
  }
  return best;
}
