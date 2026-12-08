class Solution {
    public int[] goodIndices(int[][] variables, int target) {
        List<Integer> answer = new ArrayList<>();
        for (int i = 0; i < variables.length; i++) {
            int a = variables[i][0], b = variables[i][1];
            int c = variables[i][2], m = variables[i][3];
            // The first power only matters modulo 10, so take the remainder straight away.
            int digit = powMod(a, b, 10);
            if (powMod(digit, c, m) == target) {
                answer.add(i);
            }
        }
        int[] result = new int[answer.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = answer.get(i);
        }
        return result;
    }

    // Base to the power exp, with the remainder after dividing by mod, by repeated squaring.
    private static int powMod(long base, long exp, long mod) {
        long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return (int) result;
    }
}
