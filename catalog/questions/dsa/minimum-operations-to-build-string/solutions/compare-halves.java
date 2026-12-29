class Solution {
    public int minOperations(String s) {
        int n = s.length();
        int[] best = new int[n + 1];  // best[k]: the fewest moves that build the first k letters
        for (int length = 1; length <= n; length++) {
            int appended = best[length - 1] + 1;
            best[length] = appended;
            int half = length / 2;
            int extra = length % 2;  // 1 when the length is odd
            int same = 0;
            if (extra == 0) {
                // Read both halves together, up to the first letter that differs.
                while (same < half && s.charAt(same) == s.charAt(half + same)) same++;
                if (same == half) {
                    int doubled = best[half] + 1;
                    best[length] = Math.min(appended, doubled);
                }
            }
        }
        return best[n];
    }
}
