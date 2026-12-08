class Solution {
    public int minPalindromeGap(int x) {
        StringBuilder sb = new StringBuilder();
        for (int v = x; v > 0; v >>= 1) sb.append((v & 1) == 1 ? '1' : '0');
        String bits = sb.reverse().toString();
        int n = bits.length();
        int half = (n + 1) / 2;
        int drop = n % 2;
        char[] top = bits.substring(0, half).toCharArray();
        long c = build(top, drop);
        if (c > x) return (int) (c - x);
        int i = half - 1;
        while (i >= 0 && top[i] == '1') { top[i] = '0'; i--; }
        if (i < 0) return -1;
        top[i] = '1';
        return (int) (build(top, drop) - x);
    }

    private long build(char[] top, int drop) {
        StringBuilder s = new StringBuilder(new String(top));
        for (int j = top.length - 1 - drop; j >= 0; j--) s.append(top[j]);
        long v = 0;
        for (int j = 0; j < s.length(); j++) v = v * 2 + (s.charAt(j) - '0');
        return v;
    }
}
