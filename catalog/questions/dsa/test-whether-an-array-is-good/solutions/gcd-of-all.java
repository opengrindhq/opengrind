class Solution {
    public boolean isGoodArray(int[] nums) {
        int common = 0;
        for (int x : nums) {
            common = gcd(common, x);
        }
        return common == 1;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
