class Solution {
    public String swapPairs(String s) {
        char[] chars = s.toCharArray();
        for (int i = 0; i + 1 < chars.length; i += 2) {
            char t = chars[i];
            chars[i] = chars[i + 1];
            chars[i + 1] = t;
        }
        return new String(chars);
    }
}
