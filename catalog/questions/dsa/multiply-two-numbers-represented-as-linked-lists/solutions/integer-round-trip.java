import java.math.BigInteger;

class Solution {
    public ListNode multiplyLists(ListNode first, ListNode second) {
        BigInteger a = BigInteger.ZERO;
        while (first != null) {
            a = a.multiply(BigInteger.TEN).add(BigInteger.valueOf(first.val));
            first = first.next;
        }
        BigInteger b = BigInteger.ZERO;
        while (second != null) {
            b = b.multiply(BigInteger.TEN).add(BigInteger.valueOf(second.val));
            second = second.next;
        }
        String digits = a.multiply(b).toString();
        ListNode head = null;
        for (int k = digits.length() - 1; k >= 0; k--) head = new ListNode(digits.charAt(k) - '0', head);
        return head;
    }
}
