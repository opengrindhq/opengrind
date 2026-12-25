class Solution {
    public int numComponents(ListNode head, int[] nums) {
        int components = 0;
        boolean inRun = false;
        for (ListNode node = head; node != null; node = node.next) {
            if (contains(nums, node.val)) {
                if (!inRun) components++;
                inRun = true;
            } else {
                inRun = false;
            }
        }
        return components;
    }

    private boolean contains(int[] nums, int target) {
        for (int value : nums) {
            if (value == target) return true;
        }
        return false;
    }
}
