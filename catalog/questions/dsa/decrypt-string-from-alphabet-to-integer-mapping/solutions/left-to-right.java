class Solution {
    public String freqAlphabets(String s) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < s.length()) {
            // The character two places ahead, or a space past the end of the string.
            char ahead = i + 2 < s.length() ? s.charAt(i + 2) : ' ';
            int used;
            if (ahead == '#') {
                int number = (s.charAt(i) - '0') * 10 + (s.charAt(i + 1) - '0');
                char letter = (char) ('a' + number - 1);
                out.append(letter);
                used = 3;
            } else {
                int number = s.charAt(i) - '0';
                char letter = (char) ('a' + number - 1);
                out.append(letter);
                used = 1;
            }
            i += used;
        }
        return out.toString();
    }
}
