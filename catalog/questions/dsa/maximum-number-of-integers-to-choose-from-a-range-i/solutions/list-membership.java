class Solution {
    public int maxCount(int[] banned, int n, int maxSum) {
        long total = 0;
        int count = 0;
        for (int x = 1; x <= n; x++) {
            if (contains(banned, x)) continue;
            if (total + x > maxSum) break;
            total += x;
            count++;
        }
        return count;
    }

    private boolean contains(int[] banned, int x) {
        for (int b : banned) {
            if (b == x) return true;
        }
        return false;
    }
}
