class Solution {
    public int minimumLength(String s) {
        while (true) {
            if (s.length() < 2 || s.charAt(0) != s.charAt(s.length() - 1)) return s.length();
            char mark = s.charAt(0);
            if (count(s, mark) == s.length()) return 0;
            int first = 0;
            while (s.charAt(first) == mark) first++;
            int last = s.length() - 1;
            while (s.charAt(last) == mark) last--;
            s = s.substring(first, last + 1);
        }
    }

    private int count(String s, char mark) {
        int same = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == mark) same++;
        }
        return same;
    }
}
