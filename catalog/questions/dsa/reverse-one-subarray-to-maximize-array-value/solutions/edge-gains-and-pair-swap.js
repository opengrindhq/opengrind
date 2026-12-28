function maxValueAfterReverse(nums) {
  const n = nums.length;
  let total = 0;
  for (let i = 0; i + 1 < n; i++) total += Math.abs(nums[i] - nums[i + 1]);

  // A piece that touches an end of the list changes one gap, the one at the cut.
  let endGain = 0;
  for (let cut = 0; cut + 1 < n; cut++) {
    const before = nums[cut];
    const after = nums[cut + 1];
    const oldGap = Math.abs(before - after);
    // Reverse the front: nums[0] lands beside after.
    const frontGap = Math.abs(nums[0] - after);
    const frontGain = frontGap - oldGap;
    // Reverse the back: nums[n - 1] lands beside before.
    const backGap = Math.abs(before - nums[n - 1]);
    const backGain = backGap - oldGap;
    endGain = Math.max(endGain, frontGain, backGain);
  }

  // A piece in the middle changes two gaps. Each gap is a bar on the number line.
  let earliestEnd = Infinity;
  let latestStart = -Infinity;
  for (let pair = 0; pair + 1 < n; pair++) {
    const start = Math.min(nums[pair], nums[pair + 1]);
    const end = Math.max(nums[pair], nums[pair + 1]);
    earliestEnd = Math.min(earliestEnd, end);
    latestStart = Math.max(latestStart, start);
  }

  // Both new gaps cross the space between the two bars. Below zero, the bars overlap.
  const space = latestStart - earliestEnd;
  const middleGain = 2 * space;
  return total + Math.max(endGain, middleGain);
}
