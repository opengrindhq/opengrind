function minimumTime(nums1, nums2, x) {
  const n = nums1.length;
  let totalStart = 0;
  let totalStep = 0;
  const items = []; // [step, start]
  for (let i = 0; i < n; i++) {
    totalStart += nums1[i];
    totalStep += nums2[i];
    items.push([nums2[i], nums1[i]]);
  }
  items.sort((p, q) => p[0] - q[0]); // smallest step first, so bigger steps take later seconds

  // saving[t]: the most that resets at seconds 1 to t can remove, using the values so far.
  const saving = new Array(n + 1).fill(0);
  for (let used = 1; used <= n; used++) {
    const [step, start] = items[used - 1];
    for (let second = used; second >= 1; second--) { // downward: one reset per value
      const skip = saving[second];
      const before = saving[second - 1];
      const reached = start + step * second; // what it has grown to at that second
      const take = before + reached;
      saving[second] = Math.max(skip, take);
    }
  }

  // More seconds can make the total worse, so look at every one, earliest first.
  for (let seconds = 0; seconds <= n; seconds++) {
    const grown = totalStart + seconds * totalStep;
    const removed = saving[seconds];
    const lowest = grown - removed;
    if (lowest <= x) return seconds;
  }
  return -1;
}
