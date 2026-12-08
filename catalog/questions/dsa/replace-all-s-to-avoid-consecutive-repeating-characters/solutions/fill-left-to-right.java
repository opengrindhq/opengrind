class Solution {
    public String modifyString(String s) {
        char[] chars = s.toCharArray();
        int n = chars.length;
        for (int i = 0; i < n; i++) {
            if (chars[i] != '?') continue;
            // A question mark on the right is not chosen yet, so it doesn't rule anything out.
            char left = i > 0 ? chars[i - 1] : '?';
            char right = (i + 1 < n && chars[i + 1] != '?') ? chars[i + 1] : '?';
            for (char c : "abc".toCharArray()) {
                if (c != left && c != right) {
                    chars[i] = c;
                    break;
                }
            }
        }
        return new String(chars);
    }
}
