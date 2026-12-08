function oddEvenList(head) {
  if (!head || !head.next) return head;
  let odd = head;
  const evenHead = head.next;
  let even = evenHead;
  while (even && even.next) {
    odd.next = even.next;
    odd = odd.next;
    even.next = odd.next;
    even = even.next;
  }
  odd.next = evenHead;
  return head;
}
