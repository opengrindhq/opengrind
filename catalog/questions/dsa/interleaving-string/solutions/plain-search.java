class Solution {
    private String s1, s2, s3;

    public boolean isInterleave(String s1, String s2, String s3) {
        if (s1.length() + s2.length() != s3.length()) return false;
        this.s1 = s1;
        this.s2 = s2;
        this.s3 = s3;
        boolean answer = search(0, 0);
        return answer;
    }

    // With i letters of s1 and j letters of s2 used, can the letters left make the rest of s3?
    private boolean search(int i, int j) {
        int k = i + j;
        if (k == s3.length()) return true;
        char letter = s3.charAt(k);
        String source;
        boolean fits = false;
        if (i < s1.length() && s1.charAt(i) == letter) {
            source = "s1";
            fits = search(i + 1, j);
        }
        if (!fits && j < s2.length() && s2.charAt(j) == letter) {
            source = "s2";
            fits = search(i, j + 1);
        }
        return fits;
    }
}
