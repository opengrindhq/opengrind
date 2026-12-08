class Solution {
    public boolean checkZeroOnes(String s) {
        int[] longest = new int[2];
        int run = 0;
        char prev = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            run = (ch == prev) ? run + 1 : 1;
            prev = ch;
            int k = ch - '0';
            longest[k] = Math.max(longest[k], run);
        }
        return longest[1] > longest[0];
    }
}
