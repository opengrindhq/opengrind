class Solution {
    public long[] countLetters(String s) {
        long[] freq = new long[26];
        int i = 0, n = s.length();
        while (i < n) {
            int letter;
            if (i + 2 < n && s.charAt(i + 2) == '#') {
                letter = Integer.parseInt(s.substring(i, i + 2));
                i += 3;
            } else {
                letter = s.charAt(i) - '0';
                i += 1;
            }
            long times = 1;
            if (i < n && s.charAt(i) == '[') {
                int end = s.indexOf(']', i);
                times = Long.parseLong(s.substring(i + 1, end));
                i = end + 1;
            }
            int spot = letter - 1;
            freq[spot] += times;
        }
        return freq;
    }
}
