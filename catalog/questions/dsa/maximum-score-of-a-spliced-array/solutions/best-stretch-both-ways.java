class Solution {
    public int maxScoreAfterSplice(int[] nums1, int[] nums2) {
        int n = nums1.length;
        long total1 = 0, total2 = 0;
        for (int i = 0; i < n; i++) {
            total1 += nums1[i];
            total2 += nums2[i];
        }
        long gain1 = 0, gain2 = 0;  // the most either sum can gain; 0 is swapping nothing
        long run1 = 0, run2 = 0;    // what the open stretch adds to each sum, never below 0
        for (int i = 0; i < n; i++) {
            int diff1 = nums2[i] - nums1[i], diff2 = nums1[i] - nums2[i];  // what swapping this position adds to each sum
            long change1 = run1 + diff1;
            long change2 = run2 + diff2;
            run1 = Math.max(0L, change1);  // below zero: drop the stretch and start fresh
            run2 = Math.max(0L, change2);
            gain1 = Math.max(gain1, run1);
            gain2 = Math.max(gain2, run2);
        }
        long score1 = total1 + gain1;
        long score2 = total2 + gain2;
        return (int) Math.max(score1, score2);
    }
}
