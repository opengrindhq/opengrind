class Solution {
    public int minNumber(int[] nums1, int[] nums2) {
        boolean[] inFirst = new boolean[10];
        boolean[] inSecond = new boolean[10];
        for (int d : nums1) inFirst[d] = true;
        for (int d : nums2) inSecond[d] = true;
        for (int d = 1; d <= 9; d++) {
            if (inFirst[d] && inSecond[d]) return d;
        }
        int a = Arrays.stream(nums1).min().getAsInt();
        int b = Arrays.stream(nums2).min().getAsInt();
        return Math.min(a, b) * 10 + Math.max(a, b);
    }
}
