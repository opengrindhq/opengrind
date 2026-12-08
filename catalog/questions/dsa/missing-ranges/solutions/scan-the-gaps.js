function findMissingRanges(nums, lower, upper) {
  const out = [];
  let want = lower;
  for (const num of nums) {
    if (num > want) out.push([want, num - 1]);
    want = num + 1;
  }
  if (want <= upper) out.push([want, upper]);
  return out;
}
