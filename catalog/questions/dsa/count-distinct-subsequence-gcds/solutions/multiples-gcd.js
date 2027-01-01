function countDistinctGcds(nums) {
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  const top = nums.reduce((a, b) => Math.max(a, b), 0);
  const present = new Array(top + 1).fill(false);
  for (const x of nums) present[x] = true;
  let count = 0;
  for (let d = 1; d <= top; d++) {
    const multiples = [];
    // Step through d, 2d, 3d, ... and keep the ones that are in nums.
    for (let m = d; m <= top; m += d) {
      if (present[m]) multiples.push(m);
    }
    let g = 0; // stays 0 when there are none
    for (const m of multiples) g = gcd(g, m);
    if (g === d) count++;
  }
  return count;
}
