class Solution {
    public int[] sortTransformedArray(int[] nums, int a, int b, int c) {
        int n = nums.length;
        int[] out = new int[n];
        int left = 0, right = n - 1;
        if (a >= 0) {
            // The curve rises away from its turn, so the largest unplaced result is at an end. Fill from the back.
            int pos = n - 1;
            while (left <= right) {
                int fl = f(nums[left], a, b, c);
                int fr = f(nums[right], a, b, c);
                if (fl >= fr) {
                    out[pos--] = fl;
                    left++;
                } else {
                    out[pos--] = fr;
                    right--;
                }
            }
        } else {
            // The curve falls away from its turn, so the smallest unplaced result is at an end. Fill from the front.
            int pos = 0;
            while (left <= right) {
                int fl = f(nums[left], a, b, c);
                int fr = f(nums[right], a, b, c);
                if (fl <= fr) {
                    out[pos++] = fl;
                    left++;
                } else {
                    out[pos++] = fr;
                    right--;
                }
            }
        }
        return out;
    }

    private int f(int x, int a, int b, int c) {
        return a * x * x + b * x + c;
    }
}
