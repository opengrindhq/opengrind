class Solution {
    public int countSubstrings(String s, String t) {
        int n = s.length(), m = t.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int matched = 0;
            int end = n;
            for (int r = start; r < n; r++) {
                if (s.charAt(r) == t.charAt(matched)) {
                    matched++;
                    if (matched == m) {
                        end = r;
                        break;
                    }
                }
            }
            int good = end - start;
            total += good;
        }
        return total;
    }
}
