/**
 * @param {number[]} nums
 * @param {ListNode} head
 * @return {ListNode}
 */
function modifiedList(nums, head) {
  const banned = new Set(nums);
  // The dummy node sits in front of the head, so removing the head needs no special case.
  const dummy = new ListNode(0, head);
  let tail = dummy;
  for (let node = head; node; node = node.next) {
    if (banned.has(node.val)) {
      tail.next = node.next;
    } else {
      tail = node;
    }
  }
  return dummy.next;
}
