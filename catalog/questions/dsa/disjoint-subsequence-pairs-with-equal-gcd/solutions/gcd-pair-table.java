class Solution {
    private static final int MOD = 1000000007;

    public int subsequencePairCount(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        // ways[a][b] is how many splits so far give the first side GCD a and the second GCD b. 0 is an empty side.
        int[][] ways = new int[top + 1][top + 1];
        ways[0][0] = 1;
        for (int x : nums) {
            int[][] before = ways;
            ways = new int[top + 1][];
            for (int a = 0; a <= top; a++) ways[a] = before[a].clone(); // x is left out
            int[] withX = new int[top + 1];
            for (int a = 0; a <= top; a++) withX[a] = gcd(a, x);
            for (int a = 0; a <= top; a++) {
                for (int b = 0; b <= top; b++) {
                    int count = before[a][b];
                    if (count == 0) continue;
                    int newA = withX[a], newB = withX[b];
                    ways[newA][b] = (ways[newA][b] + count) % MOD; // x joins the first side
                    ways[a][newB] = (ways[a][newB] + count) % MOD; // x joins the second side
                }
            }
        }
        int total = 0;
        for (int g = 1; g <= top; g++) total = (total + ways[g][g]) % MOD;
        return total;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
