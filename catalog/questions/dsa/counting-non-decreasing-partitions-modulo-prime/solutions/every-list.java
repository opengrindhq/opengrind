class Solution {
    private static final int MOD = 1000000007;

    public int countPartitions(int n, int k) {
        int result = countLists(n, k, 1);
        return result;
    }

    private int countLists(int left, int groups, int smallest) {
        // The last group takes all that is left.
        if (groups <= 1) return 1;
        int lists = 0;
        // Every later group is at least as big, so `groups` groups of this size must fit.
        for (int size = smallest; size <= left / groups; size++) {
            int rest = left - size;
            int found = countLists(rest, groups - 1, size);
            int soFar = (lists + found) % MOD;
            lists = soFar;
        }
        return lists;
    }
}
