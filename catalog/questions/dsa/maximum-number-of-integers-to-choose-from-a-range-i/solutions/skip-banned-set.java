class Solution {
    public int maxCount(int[] banned, int n, int maxSum) {
        Set<Integer> blocked = new HashSet<>();
        for (int b : banned) {
            blocked.add(b);
        }
        long total = 0;
        int count = 0;
        for (int x = 1; x <= n; x++) {
            if (blocked.contains(x)) continue;
            // Every larger number is bigger still, so none of them fits either.
            if (total + x > maxSum) break;
            total += x;
            count++;
        }
        return count;
    }
}
