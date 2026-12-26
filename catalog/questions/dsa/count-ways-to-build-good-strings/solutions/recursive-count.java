class Solution {
    private static final int MOD = 1_000_000_007;

    private int ways(int length, int[] blocks) {
        if (length == 0) {
            int built = 1; // nothing left to fill: one whole string
            return built;
        }
        int count = 0;
        for (int block : blocks) { // the last block
            if (length >= block) {
                int rest = length - block;
                count = (count + ways(rest, blocks)) % MOD;
            }
        }
        return count;
    }

    public int countGoodStrings(int low, int high, int zero, int one) {
        int[] blocks = {zero, one};
        long total = 0;
        for (int target = low; target <= high; target++) {
            total += ways(target, blocks);
        }
        int result = (int) (total % MOD);
        return result;
    }
}
