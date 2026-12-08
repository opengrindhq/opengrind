class Solution {
    public String makeAntiPalindrome(String s) {
        int n = s.length(), m = n / 2;
        int[] cnt = new int[26];
        for (char ch : s.toCharArray()) cnt[ch - 'a']++;
        for (int c : cnt) if (c > m) return "-1";
        char[] sorted = s.toCharArray();
        Arrays.sort(sorted);
        int[] rem = cnt.clone();
        int[] half = new int[26];
        for (int i = 0; i < m; i++) { rem[sorted[i] - 'a']--; half[sorted[i] - 'a']++; }
        int[] right = new int[m];
        for (int p = m - 1; p >= 0; p--) {
            int forbid = sorted[p] - 'a';
            List<Integer> viol = new ArrayList<>();
            for (int d = 0; d < 26; d++) if (rem[d] + half[d] > p) viol.add(d);
            for (int c = 0; c < 26; c++) {
                if (rem[c] == 0 || c == forbid) continue;
                boolean ok = true;
                for (int d : viol) if (d != c && d != forbid) ok = false;
                if (ok) { rem[c]--; half[forbid]--; right[p] = c; break; }
            }
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < m; i++) sb.append(sorted[i]);
        for (int p = m - 1; p >= 0; p--) sb.append((char) ('a' + right[p]));
        return sb.toString();
    }
}
