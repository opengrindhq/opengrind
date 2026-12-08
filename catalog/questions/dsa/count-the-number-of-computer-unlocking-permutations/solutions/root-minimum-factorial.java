class Solution {
    public int countUnlockingPermutations(int[] complexity) {
        long MOD = 1000000007L;
        for (int i = 1; i < complexity.length; i++) {
            if (complexity[i] <= complexity[0]) return 0;
        }
        long result = 1;
        for (int k = 2; k < complexity.length; k++) {
            result = result * k % MOD;
        }
        return (int) result;
    }
}
