function smallestUnreachableOr(nums) {
  const present = new Set(nums);
  let power = 1;
  while (present.has(power)) power *= 2;
  return power;
}
