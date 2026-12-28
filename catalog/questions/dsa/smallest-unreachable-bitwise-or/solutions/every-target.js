function smallestUnreachableOr(nums) {
  for (let target = 1; ; target++) {
    const fits = nums.filter((v) => (v | target) === target);
    let made = 0;
    for (const v of fits) made |= v;
    if (made !== target) return target;
  }
}
