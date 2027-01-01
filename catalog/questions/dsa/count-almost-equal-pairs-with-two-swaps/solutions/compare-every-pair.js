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
  const reachable = nums.map((x) => reach(x, width));
  let count = 0;
  for (let i = 0; i + 1 < nums.length; i++) {
    for (let j = i + 1; j < nums.length; j++) {
      let shared = false;
      for (const z of reachable[i]) {
        if (reachable[j].has(z)) {
          shared = true;
          break;
        }
      }
      if (shared) count++;
    }
  }
  return count;
}
