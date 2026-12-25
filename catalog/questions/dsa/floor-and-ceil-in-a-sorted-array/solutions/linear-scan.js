function floorAndCeil(nums, x) {
  let floor = -1;
  let ceil = -1;
  for (const v of nums) {
    if (v <= x) floor = v;
    if (v >= x && ceil === -1) ceil = v;
  }
  return [floor, ceil];
}
