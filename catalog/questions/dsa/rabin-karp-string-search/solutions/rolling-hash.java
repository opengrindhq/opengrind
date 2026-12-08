class Solution {
    public int[] findOccurrences(String text, String pattern) {
        int n = text.length(), m = pattern.length();
        List<Integer> found = new ArrayList<>();
        if (m > n) return new int[0];
        long base = 256, mod = 1000000007L;
        long top = 1;
        for (int k = 1; k < m; k++) top = top * base % mod;
        long target = 0, window = 0;
        for (int k = 0; k < m; k++) {
            target = (target * base + pattern.charAt(k)) % mod;
            window = (window * base + text.charAt(k)) % mod;
        }
        for (int i = 0; i <= n - m; i++) {
            if (window == target && text.startsWith(pattern, i)) found.add(i);
            if (i + m < n) {
                long out = text.charAt(i) * top % mod;
                window = ((window - out + mod) % mod * base + text.charAt(i + m)) % mod;
            }
        }
        return found.stream().mapToInt(Integer::intValue).toArray();
    }
}
