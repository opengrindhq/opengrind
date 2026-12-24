class Solution {
    public ListNode addHalves(ListNode head) {
        List<Integer> digits = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) digits.add(node.val);
        int n = digits.size();
        int split = (n + 1) / 2;
        int i = split - 1, j = n - 1, carry = 0;
        List<Integer> out = new ArrayList<>();
        while (i >= 0 || j >= split || carry > 0) {
            int first = 0, second = 0;
            if (i >= 0) first = digits.get(i--);
            if (j >= split) second = digits.get(j--);
            int total = first + second + carry;
            int digit = total % 10;
            out.add(digit);
            carry = total / 10;
        }
        while (out.size() > 1 && out.get(out.size() - 1) == 0) out.remove(out.size() - 1);
        if (out.isEmpty()) out.add(0);
        ListNode result = null;
        for (int digit : out) result = new ListNode(digit, result);
        return result;
    }
}
