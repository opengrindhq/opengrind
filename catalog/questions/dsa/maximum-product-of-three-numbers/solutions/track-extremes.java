class Solution {
    public int maximumProduct(int[] nums) {
        int t1 = Integer.MIN_VALUE, t2 = Integer.MIN_VALUE, t3 = Integer.MIN_VALUE;
        int m1 = Integer.MAX_VALUE, m2 = Integer.MAX_VALUE;
        for (int x : nums) {
            if (x > t1) { t3 = t2; t2 = t1; t1 = x; }
            else if (x > t2) { t3 = t2; t2 = x; }
            else if (x > t3) { t3 = x; }
            if (x < m1) { m2 = m1; m1 = x; }
            else if (x < m2) { m2 = x; }
        }
        return Math.max(t1 * t2 * t3, m1 * m2 * t1);
    }
}
