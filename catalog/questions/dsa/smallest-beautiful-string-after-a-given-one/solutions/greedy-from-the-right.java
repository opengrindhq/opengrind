class Solution {
    public String smallestBeautifulString(String s, int k) {
        int n = s.length();
        int[] t = new int[n];
        for (int i = 0; i < n; i++) t[i] = s.charAt(i) - 'a';
        for (int i = n - 1; i >= 0; i--) {
            for (int c = t[i] + 1; c < k; c++) {
                if ((i >= 1 && c == t[i - 1]) || (i >= 2 && c == t[i - 2])) continue;
                t[i] = c;
                for (int j = i + 1; j < n; j++) {
                    for (int d = 0; d < k; d++) {
                        if (d != t[j - 1] && (j < 2 || d != t[j - 2])) {
                            t[j] = d;
                            break;
                        }
                    }
                }
                StringBuilder out = new StringBuilder();
                for (int x = 0; x < n; x++) out.append((char) ('a' + t[x]));
                return out.toString();
            }
        }
        return "";
    }
}
