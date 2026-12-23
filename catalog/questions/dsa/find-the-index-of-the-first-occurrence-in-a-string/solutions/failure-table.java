class Solution {
    public int strStr(String haystack, String needle) {
        int m = needle.length();
        int[] fail = new int[m];
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && needle.charAt(i) != needle.charAt(k)) {
                k = fail[k - 1];
            }
            if (needle.charAt(i) == needle.charAt(k)) {
                k++;
            }
            fail[i] = k;
        }
        k = 0;
        for (int i = 0; i < haystack.length(); i++) {
            char letter = haystack.charAt(i);
            while (k > 0 && letter != needle.charAt(k)) {
                k = fail[k - 1];
            }
            if (letter == needle.charAt(k)) {
                k++;
            }
            // The earliest start not ruled out yet.
            int start = i - k + 1;
            if (k == m) {
                return start;
            }
        }
        return -1;
    }
}
