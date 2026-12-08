function segregateOddEvenNodes(head) {
  let oddHead = null, oddTail = null;
  let evenHead = null, evenTail = null;
  let node = head;
  while (node) {
    const following = node.next;
    if (node.val % 2 !== 0) {
      if (!oddTail) {
        oddHead = node;
      } else {
        oddTail.next = node;
      }
      oddTail = node;
    } else {
      if (!evenTail) {
        evenHead = node;
      } else {
        evenTail.next = node;
      }
      evenTail = node;
    }
    node = following;
  }

  if (evenTail) {
    evenTail.next = null;
  }
  if (!oddTail) {
    return evenHead;
  }
  oddTail.next = evenHead;
  return oddHead;
}
