class Solution {
    public String reverseWords(String s) {
        char[] chars = s.toCharArray();
        int start = 0;
        for (int i = 0; i <= chars.length; i++) {
            if (i == chars.length || chars[i] == ' ') {
                int lo = start, hi = i - 1;
                while (lo < hi) {
                    char tmp = chars[lo];
                    chars[lo] = chars[hi];
                    chars[hi] = tmp;
                    lo++;
                    hi--;
                }
                start = i + 1;
            }
        }
        return new String(chars);
    }
}
