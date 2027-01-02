class Solution {
    public int minOperations(int[] nums1, int[] nums2) {
        int sum1 = 0, sum2 = 0;
        for (int x : nums1) sum1 += x;
        for (int x : nums2) sum2 += x;
        if (sum1 > sum2) {
            return minOperations(nums2, nums1);
        }
        // nums1 has the smaller sum and will grow; nums2 will shrink.
        int gap = sum2 - sum1;
        // rooms[i] is the most of the gap that changing value i can close.
        int[] rooms = new int[nums1.length + nums2.length];
        for (int i = 0; i < nums1.length; i++) rooms[i] = 6 - nums1[i];
        for (int i = 0; i < nums2.length; i++) rooms[nums1.length + i] = nums2[i] - 1;
        int ops = 0;
        while (gap > 0) {
            int pick = 0;
            for (int i = 0; i < rooms.length; i++) {
                if (rooms[i] > rooms[pick]) pick = i;
            }
            int room = rooms[pick];
            if (room == 0) return -1;
            rooms[pick] = 0;
            int move = Math.min(room, gap);
            gap -= move;
            ops++;
        }
        return ops;
    }
}
