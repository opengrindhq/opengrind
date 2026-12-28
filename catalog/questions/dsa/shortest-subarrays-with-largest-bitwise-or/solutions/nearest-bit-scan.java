class Solution {
    public int[] smallestSubarrays(int[] nums) {
        int n = nums.length;
        int[] answer = new int[n];
        int[] nearest = new int[30];  // per bit: the nearest index at or after the current one that has the bit set
        Arrays.fill(nearest, -1);
        for (int i = n - 1; i >= 0; i--) {
            for (int b = 0; b < 30; b++) {
                if (((nums[i] >> b) & 1) == 1) nearest[b] = i;
            }
            int far = i;
            for (int b = 0; b < 30; b++) far = Math.max(far, nearest[b]);
            int length = far - i + 1;
            answer[i] = length;
        }
        return answer;
    }
}
