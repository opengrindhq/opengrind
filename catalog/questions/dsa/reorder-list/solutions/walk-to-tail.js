function reorderList(head) {
  let node = head;
  while (node && node.next) {
    let prev = node;
    while (prev.next.next) {
      prev = prev.next;
    }
    const last = prev.next;
    prev.next = null;
    last.next = node.next;
    node.next = last;
    node = last.next;
  }
}
