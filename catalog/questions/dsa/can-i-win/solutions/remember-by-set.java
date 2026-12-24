class Solution {
    public boolean canIWin(int maxChoosableInteger, int desiredTotal) {
        if (desiredTotal <= 0) return true;
        int n = maxChoosableInteger;
        // Even the whole pool falls short, so nobody ever reaches the target.
        if (n * (n + 1) / 2 < desiredTotal) return false;
        byte[] seen = new byte[1 << (n + 1)];
        return wins(0, 0, n, desiredTotal, seen);
    }

    private boolean wins(int used, int total, int n, int target, byte[] seen) {
        // The total is fixed by the picks, so the set of picks alone is the key.
        if (seen[used] != 0) return seen[used] == 1;
        boolean result = false;
        for (int pick = 1; pick <= n && !result; pick++) {
            int bit = 1 << pick;
            if ((used & bit) != 0) continue;
            int after = total + pick;
            boolean replyWins = after < target && wins(used | bit, after, n, target, seen);
            if (!replyWins) result = true;
        }
        seen[used] = (byte) (result ? 1 : 2);
        return result;
    }
}
