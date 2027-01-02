function minimumTime(nums1, nums2, x) {
  const sum = (list) => list.reduce((acc, value) => acc + value, 0);
  if (sum(nums1) <= x) return 0;
  let plans = [nums1.slice()]; // the values each plan so far leaves
  for (let second = 1; second <= nums1.length; second++) {
    const longer = [];
    for (const values of plans) {
      const grown = values.map((value, i) => value + nums2[i]);
      for (let pick = 0; pick < grown.length; pick++) {
        const left = grown.slice();
        left[pick] = 0;
        const total = sum(left);
        if (total <= x) return second;
        longer.push(left);
      }
    }
    plans = longer;
  }
  return -1;
}
