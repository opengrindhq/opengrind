class Solution {
    public int distinctAverages(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        Set<Integer> sums = new HashSet<>();
        for (int i = 0; i < n / 2; i++) {
            sums.add(ordered[i] + ordered[n - 1 - i]);
        }
        return sums.size();
    }
}
