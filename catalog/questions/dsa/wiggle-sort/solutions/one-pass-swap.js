function wiggleSort(nums) {
  const out = nums.slice();
  for (let i = 0; i + 1 < out.length; i++) {
    const up = i % 2 === 0;
    if ((up && out[i] > out[i + 1]) || (!up && out[i] < out[i + 1])) {
      [out[i], out[i + 1]] = [out[i + 1], out[i]];
    }
  }
  return out;
}
