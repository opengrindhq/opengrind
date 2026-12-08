class Solution {
    public int[] advantageCount(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int[] ranked = nums1.clone();
        Arrays.sort(ranked);
        // Positions from the strongest opponent down.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(nums2[y], nums2[x]));
        int[] answer = new int[n];
        int lo = 0, hi = n - 1;
        for (int i : order) {
            if (ranked[hi] > nums2[i]) {
                answer[i] = ranked[hi--];
            } else {
                // Nothing left can beat this opponent, so spend the weakest number here.
                answer[i] = ranked[lo++];
            }
        }
        return answer;
    }
}
