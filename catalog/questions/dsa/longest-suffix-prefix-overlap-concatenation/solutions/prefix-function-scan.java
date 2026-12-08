class Solution {
    public String joinByOverlap(String str1, String str2) {
        int first = overlap(str1, str2);
        int second = overlap(str2, str1);
        return first >= second ? str1 + str2 : str2 + str1;
    }

    // Longest prefix of b that is also a suffix of a.
    private static int overlap(String a, String b) {
        int m = b.length();
        int[] pi = new int[m];
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && b.charAt(i) != b.charAt(k)) k = pi[k - 1];
            if (b.charAt(i) == b.charAt(k)) k++;
            pi[i] = k;
        }
        k = 0;
        for (int i = 0; i < a.length(); i++) {
            char ch = a.charAt(i);
            if (k == m) k = pi[k - 1];
            while (k > 0 && b.charAt(k) != ch) k = pi[k - 1];
            if (b.charAt(k) == ch) k++;
        }
        return k;
    }
}
