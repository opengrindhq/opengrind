function largestInteger(nums, k) {
  let best = -1;
  for (const x of nums) {
    // Look through every window for x. A window holding several copies still counts once.
    let windows = 0;
    for (let start = 0; start + k <= nums.length; start++) {
      if (nums.slice(start, start + k).includes(x)) windows++;
    }
    if (windows === 1 && x > best) best = x;
  }
  return best;
}
