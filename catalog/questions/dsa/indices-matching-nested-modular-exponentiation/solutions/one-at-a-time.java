class Solution {
    public int[] goodIndices(int[][] variables, int target) {
        List<Integer> answer = new ArrayList<>();
        for (int i = 0; i < variables.length; i++) {
            int a = variables[i][0], b = variables[i][1];
            int c = variables[i][2], m = variables[i][3];
            long digit = powMod(a, b, 10);
            long value = powMod(digit, c, m);
            if (value == target) {
                answer.add(i);
            }
        }
        int[] indices = new int[answer.size()];
        for (int i = 0; i < indices.length; i++) {
            indices[i] = answer.get(i);
        }
        return indices;
    }

    // Multiply exp copies of base, one at a time, keeping only the remainder by mod.
    private static long powMod(long base, long exp, long mod) {
        long result = 1 % mod;
        for (long used = 0; used < exp; used++) {
            long product = result * base;
            result = product % mod;
        }
        return result;
    }
}
