class Solution {
    public ListNode doubleIt(ListNode head) {
        List<Integer> digits = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) digits.add(node.val);
        int carry = 0;
        ListNode result = null;
        // Walk from the last digit to the first, so each carry lands on the digit before it.
        for (int i = digits.size() - 1; i >= 0; i--) {
            int digit = digits.get(i);
            int total = 2 * digit + carry;
            carry = total / 10;
            result = new ListNode(total % 10, result);
        }
        if (carry > 0) result = new ListNode(carry, result);
        return result;
    }
}
