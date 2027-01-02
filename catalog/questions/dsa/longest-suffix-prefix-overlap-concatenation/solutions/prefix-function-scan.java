class Solution {
    public String joinByOverlap(String str1, String str2) {
        int first = overlap(str1, str2);
        int second = overlap(str2, str1);
        return first >= second ? str1 + str2 : str2 + str1;
    }

    // Longest prefix of b that is also a suffix of a.
    private static int overlap(String a, String b) {
        int n = a.length(), m = b.length();
        int[] fail = failTable(b);
        int k = 0;
        int start = 0;
        for (int i = 0; i < n; i++) {
            char ch = a.charAt(i);
            if (k == m) k = fail[k - 1];
            while (k > 0 && b.charAt(k) != ch) k = fail[k - 1];
            if (b.charAt(k) == ch) k++;
            start = i - k + 1;  // the earliest start in a that still fits b
        }
        return n - start;
    }

    // table[i] is the length of the longest shorter prefix of s that also ends at letter i.
    private static int[] failTable(String s) {
        int[] table = new int[s.length()];
        int k = 0;
        for (int i = 1; i < s.length(); i++) {
            while (k > 0 && s.charAt(i) != s.charAt(k)) k = table[k - 1];
            if (s.charAt(i) == s.charAt(k)) k++;
            table[i] = k;
        }
        return table;
    }
}
