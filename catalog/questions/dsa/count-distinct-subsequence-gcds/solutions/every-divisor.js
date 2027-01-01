function countDistinctGcds(nums) {
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  const top = nums.reduce((a, b) => Math.max(a, b), 0);
  let count = 0;
  for (let d = 1; d <= top; d++) {
    const multiples = [];
    // Scan the whole array for the values divisible by d.
    for (const x of nums) {
      if (x % d === 0) multiples.push(x);
    }
    let g = 0; // stays 0 when there are none
    for (const m of multiples) g = gcd(g, m);
    if (g === d) count++;
  }
  return count;
}
