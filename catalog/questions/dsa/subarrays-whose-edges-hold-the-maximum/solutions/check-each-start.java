class Solution {
    public long numberOfSubarrays(int[] nums) {
        long total = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int first = nums[i];
            int largest = first;
            for (int j = i; j < n; j++) {
                int last = nums[j];
                largest = Math.max(largest, last);
                boolean counts = first == largest && last == largest;
                if (counts) {
                    total++;
                }
            }
        }
        return total;
    }
}
