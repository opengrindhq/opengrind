function wiggleSort(nums) {
  const out = nums.slice().sort((a, b) => a - b);
  for (let i = 1; i + 1 < out.length; i += 2) {
    const left = out[i];
    const right = out[i + 1];
    out[i] = right;
    out[i + 1] = left;
  }
  return out;
}
