class Solution {
    public int countSubstrings(String s, String t) {
        int n = s.length(), m = t.length();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
                int pairs = 0;   // pairs that start here and differ in exactly one position
                for (int k = 0; k < Math.min(n - i, m - j); k++) {
                    int a = i + k, b = j + k;  // the two positions compared now
                    if (s.charAt(a) != t.charAt(b)) {
                        differ++;
                    }
                    if (differ == 2) {
                        break;
                    }
                    if (differ == 1) {
                        pairs++;
                    }
                }
                total += pairs;
            }
        }
        return total;
    }
}
