function minMaxDistance(positions, k) {
  let low = 0, high = positions[positions.length - 1] - positions[0];
  for (let iter = 0; iter < 100; iter++) {
    const mid = (low + high) / 2;
    let needed = 0;
    for (let i = 1; i < positions.length; i++) {
      needed += Math.ceil((positions[i] - positions[i - 1]) / mid) - 1;
    }
    if (needed <= k) high = mid;
    else low = mid;
  }
  return high;
}
