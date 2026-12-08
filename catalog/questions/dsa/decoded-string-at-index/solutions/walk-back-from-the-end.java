class Solution {
    public String decodeAtIndex(String s, int k) {
        long size = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            size = (ch >= '2' && ch <= '9') ? size * (ch - '0') : size + 1;
        }
        long t = k - 1;
        for (int i = s.length() - 1; i >= 0; i--) {
            char ch = s.charAt(i);
            if (ch >= '2' && ch <= '9') {
                size /= (ch - '0');
                t %= size;
            } else {
                if (t == size - 1) {
                    return String.valueOf(ch);
                }
                size--;
            }
        }
        return "";
    }
}
