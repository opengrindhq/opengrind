function countTriplets(head, x) {
  let tail = head;
  while (tail.next) tail = tail.next;
  let count = 0;
  for (let first = head; first; first = first.next) {
    let left = first.next;
    let right = tail;
    while (left && left !== right && right.next !== left) {
      const fixed = first.val;
      const low = left.val;
      const high = right.val;
      const total = fixed + low + high;
      if (total === x) {
        count++;
        left = left.next;
        right = right.prev;
      } else if (total < x) {
        left = left.next;
      } else {
        right = right.prev;
      }
    }
  }
  return count;
}
