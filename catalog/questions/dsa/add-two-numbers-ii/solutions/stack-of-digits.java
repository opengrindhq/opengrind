class Solution {
    public ListNode addTwoNumbers(ListNode l1, ListNode l2) {
        Deque<Integer> stack1 = new ArrayDeque<>();
        Deque<Integer> stack2 = new ArrayDeque<>();
        for (ListNode node = l1; node != null; node = node.next) stack1.push(node.val);
        for (ListNode node = l2; node != null; node = node.next) stack2.push(node.val);
        ListNode head = null;
        int carry = 0;
        while (!stack1.isEmpty() || !stack2.isEmpty() || carry != 0) {
            int total = carry;
            if (!stack1.isEmpty()) total += stack1.pop();
            if (!stack2.isEmpty()) total += stack2.pop();
            carry = total / 10;
            int digit = total % 10;
            head = new ListNode(digit, head);
        }
        return head;
    }
}
