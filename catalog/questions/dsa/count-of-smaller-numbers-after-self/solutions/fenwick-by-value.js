function countSmaller(nums) {
  const OFFSET = 10001; // maps values from -10^4 to 10^4 onto positions 1 to 20001
  const SIZE = 20001;
  const tree = new Array(SIZE + 1).fill(0); // Fenwick tree: how many values have been seen at each position
  const counts = new Array(nums.length).fill(0);
  for (let i = nums.length - 1; i >= 0; i--) {
    const pos = nums[i] + OFFSET;
    let total = 0;
    for (let j = pos - 1; j > 0; j -= j & -j) {
      total += tree[j];
    }
    counts[i] = total;
    for (let j = pos; j <= SIZE; j += j & -j) {
      tree[j]++;
    }
  }
  return counts;
}
