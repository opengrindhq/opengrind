class Solution {
    public int countDistinctGcds(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        boolean[] present = new boolean[top + 1];
        for (int x : nums) present[x] = true;
        int count = 0;
        for (int d = 1; d <= top; d++) {
            int g = 0;
            for (int m = d; m <= top; m += d) {
                if (present[m]) g = gcd(g, m);
            }
            if (g == d) count++;
        }
        return count;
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
