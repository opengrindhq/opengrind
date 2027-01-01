class Solution {
    public int minimumRightShifts(int[] nums) {
        int n = nums.length;
        for (int shifts = 0; shifts < n; shifts++) {
            // After this many right shifts, the value from position start is at the front.
            int start = (n - shifts) % n;
            int[] row = new int[n];
            System.arraycopy(nums, start, row, 0, n - start);
            System.arraycopy(nums, 0, row, n - start, start);
            boolean inOrder = true;
            for (int i = 0; i < n - 1; i++) {
                int value = row[i];
                int after = row[i + 1];
                if (value > after) {
                    inOrder = false;
                    break;
                }
            }
            if (inOrder) {
                return shifts;
            }
        }
        return -1;
    }
}
