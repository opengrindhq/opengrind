class Solution {
    public int[] extremeMedians(int[] nums, int k) {
        int[] s = nums.clone();
        Arrays.sort(s);
        int n = s.length;
        int m = (k - 1) / 2;
        return new int[]{s[n - k + m], s[m]};
    }
}
