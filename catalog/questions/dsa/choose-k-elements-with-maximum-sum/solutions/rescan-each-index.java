class Solution {
    public long[] findMaxSum(int[] nums1, int[] nums2, int k) {
        int n = nums1.length;
        long[] answer = new long[n];
        for (int i = 0; i < n; i++) {
            int limit = nums1[i];
            // Only a strictly smaller nums1 value counts, so position i and its ties stay out.
            List<Integer> smaller = new ArrayList<>();
            for (int j = 0; j < n; j++) {
                if (nums1[j] < limit) smaller.add(nums2[j]);
            }
            smaller.sort(Collections.reverseOrder());
            int taken = Math.min(k, smaller.size());
            long total = 0;
            for (int t = 0; t < taken; t++) total += smaller.get(t);
            answer[i] = total;
        }
        return answer;
    }
}
