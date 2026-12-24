class Solution {
    public boolean backspaceCompare(String s, String t) {
        int i = s.length() - 1, j = t.length() - 1;
        while (true) {
            i = keptIndex(s, i);
            j = keptIndex(t, j);
            if (i < 0 || j < 0) return i < 0 && j < 0;
            if (s.charAt(i) != t.charAt(j)) return false;
            i--;
            j--;
        }
    }

    private static int keptIndex(String text, int pos) {
        int skip = 0;
        while (pos >= 0) {
            char ch = text.charAt(pos);
            if (ch == '#') skip++;
            else if (skip > 0) skip--;
            else break;
            pos--;
        }
        return pos;
    }
}
