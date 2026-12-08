class Solution {
    public ListNode addHalves(ListNode head) {
        List<Integer> digits = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) digits.add(node.val);
        int n = digits.size();
        int first = (n + 1) / 2;
        int i = first - 1, j = n - 1, carry = 0;
        List<Integer> out = new ArrayList<>();
        while (i >= 0 || j >= first || carry > 0) {
            int total = carry;
            if (i >= 0) total += digits.get(i--);
            if (j >= first) total += digits.get(j--);
            out.add(total % 10);
            carry = total / 10;
        }
        while (out.size() > 1 && out.get(out.size() - 1) == 0) out.remove(out.size() - 1);
        if (out.isEmpty()) out.add(0);
        ListNode result = null;
        for (int d : out) result = new ListNode(d, result);
        return result;
    }
}
