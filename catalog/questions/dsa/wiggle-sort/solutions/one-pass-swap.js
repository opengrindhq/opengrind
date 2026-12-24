function wiggleSort(nums) {
  const out = nums.slice();
  for (let i = 0; i + 1 < out.length; i++) {
    const left = out[i];
    const right = out[i + 1];
    const valley = i % 2 === 0;
    if ((valley && left > right) || (!valley && left < right)) {
      out[i] = right;
      out[i + 1] = left;
    }
  }
  return out;
}
