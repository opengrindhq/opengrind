class Solution {
    public int minRotations(String s) {
        int n = s.length();
        // border[i] is the length of the longest border of the first i + 1 letters.
        int[] border = new int[n];
        int same = 0;
        for (int i = 1; i < n; i++) {
            while (same > 0 && s.charAt(i) != s.charAt(same)) same = border[same - 1];
            if (s.charAt(i) == s.charAt(same)) same++;
            border[i] = same;
        }
        int turns = n - border[n - 1];
        return n % turns == 0 ? turns : n;
    }
}
