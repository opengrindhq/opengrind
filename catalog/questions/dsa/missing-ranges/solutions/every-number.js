function findMissingRanges(nums, lower, upper) {
  const present = new Set(nums);
  const out = [];
  let start = null;
  for (let x = lower; x <= upper; x++) {
    if (present.has(x)) {
      if (start !== null) {
        out.push([start, x - 1]);
        start = null;
      }
    } else if (start === null) {
      start = x;
    }
  }
  if (start !== null) out.push([start, upper]);
  return out;
}
