function nodesBetweenCriticalPoints(head) {
  let first = -1;
  let last = -1;
  let minGap = Infinity;
  let prev = head;
  let cur = head.next;
  let index = 1;
  while (cur.next) {
    const nxt = cur.next;
    if ((cur.val > prev.val && cur.val > nxt.val) || (cur.val < prev.val && cur.val < nxt.val)) {
      if (first === -1) {
        first = index;
      } else {
        minGap = Math.min(minGap, index - last);
      }
      last = index;
    }
    prev = cur;
    cur = nxt;
    index++;
  }
  if (first === -1 || first === last) return [-1, -1];
  return [minGap, last - first];
}
