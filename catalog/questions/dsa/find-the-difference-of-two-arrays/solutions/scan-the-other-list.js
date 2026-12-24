function scan(values, wanted) {
  for (let position = 0; position < values.length; position++) {
    if (values[position] === wanted) return position;
  }
  return values.length; // not there: every value was compared
}

function findDifference(nums1, nums2) {
  const only1 = [];
  const only2 = [];
  for (const x of nums1) {
    const stop2 = scan(nums2, x);
    if (stop2 === nums2.length && !only1.includes(x)) only1.push(x);
  }
  for (const y of nums2) {
    const stop1 = scan(nums1, y);
    if (stop1 === nums1.length && !only2.includes(y)) only2.push(y);
  }
  return [only1, only2];
}
