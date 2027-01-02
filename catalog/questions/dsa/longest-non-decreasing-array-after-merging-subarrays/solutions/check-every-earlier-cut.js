function longestNondecreasingLength(nums) {
  const n = nums.length;
  const prefix = new Array(n + 1).fill(0); // prefix[i]: the sum of the first i numbers
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
  const blocks = new Array(n + 1).fill(0); // blocks[i]: the most blocks the first i numbers can form
  const last = new Array(n + 1).fill(0); // last[i]: the smallest last block that goes with it
  for (let i = 1; i <= n; i++) {
    let cut = 0; // where the best last block starts
    for (let j = 0; j < i; j++) { // the last block runs from cut j to cut i
      const block = prefix[i] - prefix[j];
      if (block < last[j]) continue; // smaller than the block before it
      if (blocks[j] > blocks[cut] || (blocks[j] === blocks[cut] && prefix[j] > prefix[cut])) {
        cut = j;
      }
    }
    blocks[i] = blocks[cut] + 1;
    last[i] = prefix[i] - prefix[cut];
  }
  return blocks[n];
}
