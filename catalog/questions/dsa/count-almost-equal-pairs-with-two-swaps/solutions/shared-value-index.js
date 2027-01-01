const reach = (x, width) => {
  const digits = String(x).padStart(width, "0");
  const values = new Set([x]);
  for (let a = 0; a < digits.length; a++) {
    for (let b = a + 1; b < digits.length; b++) {
      const swapped = digits.split("");
      [swapped[a], swapped[b]] = [swapped[b], swapped[a]];
      values.add(Number(swapped.join("")));
    }
  }
  return values;
};

function countAlmostEqualPairs(nums) {
  const width = String(nums.reduce((a, b) => Math.max(a, b))).length;
  let count = 0;
  const seen = new Map();
  const holders = new Map();
  for (const x of nums) {
    const reachable = reach(x, width);
    const earlier = new Set();
    for (const z of reachable) {
      if (holders.has(z)) for (const v of holders.get(z)) earlier.add(v);
    }
    let found = 0;
    for (const v of earlier) found += seen.get(v);
    count += found;
    seen.set(x, (seen.get(x) || 0) + 1);
    for (const z of reachable) {
      if (!holders.has(z)) holders.set(z, new Set());
      holders.get(z).add(x);
    }
  }
  return count;
}
