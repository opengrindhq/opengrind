function reverseEvenLengthGroups(head) {
  const dummy = new ListNode(0, head);
  let prev = dummy;
  let size = 1;
  while (prev.next !== null) {
    const first = prev.next;
    let last = prev;
    let count = 0;
    while (count < size && last.next !== null) {
      last = last.next;
      count++;
    }
    const after = last.next;
    if (count % 2 === 0) {
      // Reverse the group in place, then hook it back in front of the rest of the list.
      let newHead = after;
      let cur = first;
      for (let i = 0; i < count; i++) {
        const nxt = cur.next;
        cur.next = newHead;
        newHead = cur;
        cur = nxt;
      }
      prev.next = newHead;
      prev = first;
    } else {
      prev = last;
    }
    size++;
  }
  return dummy.next;
}
