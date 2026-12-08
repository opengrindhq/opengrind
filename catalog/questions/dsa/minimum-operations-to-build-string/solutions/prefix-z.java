class Solution {
    public int minOperations(String s) {
        int n = s.length();
        int[] z = new int[n];
        if (n > 0) z[0] = n;
        int l = 0, r = 0;
        for (int i = 1; i < n; i++) {
            if (i < r) z[i] = Math.min(r - i, z[i - l]);
            while (i + z[i] < n && s.charAt(z[i]) == s.charAt(i + z[i])) z[i]++;
            if (i + z[i] > r) { l = i; r = i + z[i]; }
        }
        int[] best = new int[n + 1];
        for (int len = 1; len <= n; len++) {
            best[len] = best[len - 1] + 1;
            int half = len / 2;
            if (len % 2 == 0 && z[half] >= half) best[len] = Math.min(best[len], best[half] + 1);
        }
        return best[n];
    }
}
