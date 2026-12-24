import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean canIWin(int maxChoosableInteger, int desiredTotal) {
        int n = maxChoosableInteger;
        if (desiredTotal <= 0) return true;
        // Even the whole pool falls short, so nobody ever reaches the target.
        if (n * (n + 1) / 2 < desiredTotal) return false;
        return wins(new HashSet<>(), 0, n, desiredTotal);
    }

    // Can the player to move force a win from here?
    private boolean wins(Set<Integer> taken, int total, int n, int target) {
        boolean result = false;
        for (int pick = 1; pick <= n && !result; pick++) {
            if (taken.contains(pick)) continue;
            int after = total + pick;
            Set<Integer> next = new HashSet<>(taken);
            next.add(pick);
            boolean replyWins = after < target && wins(next, after, n, target);
            if (!replyWins) result = true;
        }
        return result;
    }
}
