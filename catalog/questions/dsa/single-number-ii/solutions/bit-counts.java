class Solution {
    public int singleNumber(int[] nums) {
        int answer = 0;
        for (int bit = 0; bit < 32; bit++) {
            int ones = 0;
            for (int x : nums) {
                ones += (x >>> bit) & 1;
            }
            if (ones % 3 != 0) {
                answer |= 1 << bit;
            }
        }
        return answer;
    }
}
