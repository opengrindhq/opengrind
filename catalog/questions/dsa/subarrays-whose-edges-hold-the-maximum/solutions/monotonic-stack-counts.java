class Solution {
    public long numberOfSubarrays(int[] nums) {
        long total = 0;
        int[] values = new int[nums.length];
        long[] copies = new long[nums.length];
        int top = 0;
        for (int x : nums) {
            while (top > 0 && values[top - 1] < x) {
                top--;
            }
            if (top > 0 && values[top - 1] == x) {
                total += copies[top - 1];
                copies[top - 1]++;
            } else {
                values[top] = x;
                copies[top] = 1;
                top++;
            }
            total++;
        }
        return total;
    }
}
