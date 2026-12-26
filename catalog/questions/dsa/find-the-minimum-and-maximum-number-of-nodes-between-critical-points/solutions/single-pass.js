function nodesBetweenCriticalPoints(head) {
  let first = -1;
  let last = -1;
  let minGap = Infinity;
  let maxGap = -1;
  let prev = head;
  let cur = head.next;
  let index = 1;
  while (cur.next) {
    const nxt = cur.next;
    const peak = cur.val > prev.val && cur.val > nxt.val;
    const valley = cur.val < prev.val && cur.val < nxt.val;
    if (peak || valley) {
      if (first === -1) {
        first = index;
      } else {
        const gap = index - last;
        minGap = Math.min(minGap, gap);
        maxGap = index - first;
      }
      last = index;
    }
    prev = cur;
    cur = nxt;
    index++;
  }
  if (first === -1 || first === last) return [-1, -1];
  return [minGap, maxGap];
}
