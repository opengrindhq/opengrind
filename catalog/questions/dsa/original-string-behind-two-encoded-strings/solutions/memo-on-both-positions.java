class Solution {
    private String s1, s2;
    private Map<String, Boolean> memo;

    public boolean possiblyEquals(String s1, String s2) {
        this.s1 = s1;
        this.s2 = s2;
        this.memo = new HashMap<>();
        boolean answer = can(0, 0, 0);
        return answer;
    }

    private static boolean isDigit(char c) {
        return c >= '0' && c <= '9';
    }

    // A run of digits can split into several numbers, so each prefix of the run is one reading.
    private static List<String> readings(String s, int i) {
        int end = i;
        while (end < s.length() && isDigit(s.charAt(end))) end++;
        List<String> out = new ArrayList<>();
        for (int stop = i + 1; stop <= end; stop++) out.add(s.substring(i, stop));
        return out;
    }

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    // Only the string that is behind moves, so the one ahead waits for it.
    private boolean can(int i, int j, int gap) {
        int n1 = s1.length(), n2 = s2.length();
        if (i == n1 && j == n2) return gap == 0;
        String state = i + "," + j + "," + gap;
        Boolean known = memo.get(state);
        if (known != null) return known;
        boolean works = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2.charAt(j))) {
                    for (String piece : readings(s2, j)) {
                        if (can(i, j + piece.length(), gap - Integer.parseInt(piece))) { works = true; break; }
                    }
                } else {
                    works = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1.charAt(i))) {
                    for (String piece : readings(s1, i)) {
                        if (can(i + piece.length(), j, gap + Integer.parseInt(piece))) { works = true; break; }
                    }
                } else {
                    works = can(i + 1, j, gap + 1);
                }
            }
        } else {
            // Both strings stand at the same place in the original.
            if (i < n1 && isDigit(s1.charAt(i))) {
                for (String piece : readings(s1, i)) {
                    if (can(i + piece.length(), j, Integer.parseInt(piece))) { works = true; break; }
                }
            }
            if (!works && j < n2 && isDigit(s2.charAt(j))) {
                for (String piece : readings(s2, j)) {
                    if (can(i, j + piece.length(), -Integer.parseInt(piece))) { works = true; break; }
                }
            }
            if (!works && i < n1 && j < n2 && !isDigit(s1.charAt(i)) && s1.charAt(i) == s2.charAt(j)) {
                works = can(i + 1, j + 1, 0);
            }
        }
        memo.put(state, works);
        return works;
    }
}
