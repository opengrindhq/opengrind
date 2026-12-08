class Solution {
    public int numComponents(ListNode head, int[] nums) {
        Set<Integer> wanted = new HashSet<>();
        for (int value : nums) wanted.add(value);
        int components = 0;
        boolean inRun = false;
        for (ListNode node = head; node != null; node = node.next) {
            if (wanted.contains(node.val)) {
                if (!inRun) components++;
                inRun = true;
            } else {
                inRun = false;
            }
        }
        return components;
    }
}
