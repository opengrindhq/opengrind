function insertGreatestCommonDivisors(head) {
  let node = head;
  while (node && node.next) {
    const nxt = node.next;
    let a = node.val;
    let b = nxt.val;
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    node.next = new ListNode(a, nxt);
    node = nxt;
  }
  return head;
}
