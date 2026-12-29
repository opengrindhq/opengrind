class Solution {
    // later[j][c + 1]: the cheapest total for the rest, when the untouched elements start at j
    // and the carried element is at index c (-1 for none).
    public int minCost(int[] nums) {
        int n = nums.length;
        int[][] later = new int[n + 4][];
        for (int j = n; j >= 0; j--) {
            int[] row = new int[j + 1];
            int tail = n - j;
            for (int c = -1; c < j; c++) {
                int v;
                if (c < 0) {
                    if (tail == 0) {
                        v = 0;
                    } else if (tail < 3) {
                        v = 0;
                        for (int t = j; t < n; t++) v = Math.max(v, nums[t]);
                    } else {
                        int[] r3 = later[j + 3];
                        int payFront = Math.max(nums[j + 1], nums[j + 2]);
                        int payMiddle = Math.max(nums[j], nums[j + 2]);
                        int payLast = Math.max(nums[j], nums[j + 1]);
                        int leaveFront = payFront + r3[j + 1];
                        int leaveMiddle = payMiddle + r3[j + 2];
                        int leaveLast = payLast + r3[j + 3];
                        v = Math.min(leaveFront, Math.min(leaveMiddle, leaveLast));
                    }
                } else {
                    if (tail == 0) {
                        v = nums[c];
                    } else if (tail == 1) {
                        v = Math.max(nums[c], nums[j]);
                    } else {
                        int[] r2 = later[j + 2];
                        int payFront = Math.max(nums[j], nums[j + 1]);
                        int payMiddle = Math.max(nums[c], nums[j + 1]);
                        int payLast = Math.max(nums[c], nums[j]);
                        int leaveFront = payFront + r2[c + 1];
                        int leaveMiddle = payMiddle + r2[j + 1];
                        int leaveLast = payLast + r2[j + 2];
                        v = Math.min(leaveFront, Math.min(leaveMiddle, leaveLast));
                    }
                }
                row[c + 1] = v;
            }
            later[j] = row;
        }
        return later[0][0];
    }
}
