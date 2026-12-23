class Solution {
    public boolean isPalindrome(ListNode head) {
        List<Integer> values = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }
        int left = 0, right = values.size() - 1;
        while (left < right) {
            int front = values.get(left), back = values.get(right);
            if (front != back) return false;
            left++;
            right--;
        }
        return true;
    }
}
