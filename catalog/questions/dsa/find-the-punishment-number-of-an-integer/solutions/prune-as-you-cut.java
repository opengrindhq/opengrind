class Solution {
    public int punishmentNumber(int n) {
        int total = 0;
        for (int i = 1; i <= n; i++) {
            if (canSplit(Integer.toString(i * i), i, 0, 0)) total += i * i;
        }
        return total;
    }

    private boolean canSplit(String digits, int target, int start, int running) {
        if (start == digits.length()) return running == target;
        int piece = 0;
        for (int end = start; end < digits.length(); end++) {
            piece = piece * 10 + (digits.charAt(end) - '0');
            // Once the running total is over the target, later pieces and longer pieces can't bring it back.
            if (running + piece > target) break;
            if (canSplit(digits, target, end + 1, running + piece)) return true;
        }
        return false;
    }
}
