function insertGreatestCommonDivisors(head) {
  let node = head;
  while (node && node.next) {
    const nxt = node.next;
    let a = node.val;
    let b = nxt.val;
    while (b !== 0) {
      const left = a % b; // what stays of a after cutting b off as often as it fits
      a = b;
      b = left;
    }
    const middle = new ListNode(a, nxt);
    node.next = middle;
    node = nxt; // past the new node, to the next original one
  }
  return head;
}
