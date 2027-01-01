class Solution {
    public int countMatches(String s, String u) {
        int n = s.length(), m = u.length();
        int count = 0;
        for (int start = 0; start + m <= n; start++) {
            // The first place where the window and u differ.
            int p = 0;
            while (p < m && s.charAt(start + p) == u.charAt(p)) p++;

            // Only a swap of that letter with the next one can repair it. The rest must already agree.
            int end = p;
            if (p + 1 < m && s.charAt(start + p) == u.charAt(p + 1) && s.charAt(start + p + 1) == u.charAt(p)) {
                end = p + 2;
                while (end < m && s.charAt(start + end) == u.charAt(end)) end++;
            }

            if (end == m) count++;
        }
        return count;
    }
}
