function insertGreatestCommonDivisors(head) {
  if (head.next === null) return head; // no pair, so no gap to fill
  let node = head;
  while (node.next) {
    const nxt = node.next;
    // 1 divides everything, so the loop always stops on a common divisor.
    let piece = Math.min(node.val, nxt.val);
    for (; piece > 0; piece--) {
      const over1 = node.val % piece;
      const over2 = nxt.val % piece;
      if (over1 === 0 && over2 === 0) break;
    }
    const middle = new ListNode(piece, nxt);
    node.next = middle;
    node = nxt; // past the new node, to the next original one
  }
  return head;
}
