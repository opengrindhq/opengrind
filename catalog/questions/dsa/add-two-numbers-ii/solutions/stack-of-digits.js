function addTwoNumbers(l1, l2) {
  const stack1 = [];
  const stack2 = [];
  for (let node = l1; node; node = node.next) stack1.push(node.val);
  for (let node = l2; node; node = node.next) stack2.push(node.val);
  let head = null;
  let carry = 0;
  while (stack1.length || stack2.length || carry) {
    let total = carry;
    if (stack1.length) total += stack1.pop();
    if (stack2.length) total += stack2.pop();
    carry = Math.floor(total / 10);
    const digit = total % 10;
    head = new ListNode(digit, head);
  }
  return head;
}
