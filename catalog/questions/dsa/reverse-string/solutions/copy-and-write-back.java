class Solution {
    public void reverseString(char[] s) {
        int n = s.length;
        char[] backwards = new char[n];
        for (int i = 0; i < n; i++) backwards[i] = s[n - 1 - i];
        for (int i = 0; i < n; i++) s[i] = backwards[i];
    }
}
