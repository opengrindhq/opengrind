class Solution {
    private String s1, s2;
    private Map<String, Boolean> memo;

    public boolean possiblyEquals(String s1, String s2) {
        this.s1 = s1;
        this.s2 = s2;
        this.memo = new HashMap<>();
        return can(0, 0, 0);
    }

    private static boolean isDigit(char c) {
        return c >= '0' && c <= '9';
    }

    // Each prefix of a run of digits is one number: {characters used, value}.
    private static List<int[]> readings(String s, int i) {
        int end = i;
        while (end < s.length() && isDigit(s.charAt(end))) end++;
        List<int[]> out = new ArrayList<>();
        for (int t = 1; t <= end - i; t++) {
            out.add(new int[] {t, Integer.parseInt(s.substring(i, i + t))});
        }
        return out;
    }

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    private boolean can(int i, int j, int gap) {
        int n1 = s1.length(), n2 = s2.length();
        if (i == n1 && j == n2) return gap == 0;
        String key = i + "," + j + "," + gap;
        Boolean known = memo.get(key);
        if (known != null) return known;
        boolean result = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2.charAt(j))) {
                    for (int[] r : readings(s2, j)) {
                        if (can(i, j + r[0], gap - r[1])) { result = true; break; }
                    }
                } else {
                    result = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1.charAt(i))) {
                    for (int[] r : readings(s1, i)) {
                        if (can(i + r[0], j, gap + r[1])) { result = true; break; }
                    }
                } else {
                    result = can(i + 1, j, gap + 1);
                }
            }
        } else {
            if (i < n1 && isDigit(s1.charAt(i))) {
                for (int[] r : readings(s1, i)) {
                    if (can(i + r[0], j, r[1])) { result = true; break; }
                }
            }
            if (!result && j < n2 && isDigit(s2.charAt(j))) {
                for (int[] r : readings(s2, j)) {
                    if (can(i, j + r[0], -r[1])) { result = true; break; }
                }
            }
            if (!result && i < n1 && j < n2 && !isDigit(s1.charAt(i)) && s1.charAt(i) == s2.charAt(j)) {
                result = can(i + 1, j + 1, 0);
            }
        }
        memo.put(key, result);
        return result;
    }
}
