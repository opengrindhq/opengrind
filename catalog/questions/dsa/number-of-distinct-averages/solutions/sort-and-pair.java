class Solution {
    public int distinctAverages(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        Set<Integer> sums = new HashSet<>();
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            int low = ordered[i], high = ordered[j];
            int total = low + high;
            sums.add(total);
        }
        return sums.size();
    }
}
