class Solution {
    public int maximumGain(String s, int x, int y) {
        StringBuilder rest = new StringBuilder();
        if (x >= y) {
            int gained = strip(s, 'a', 'b', x, rest);
            return gained + strip(rest.toString(), 'b', 'a', y, new StringBuilder());
        }
        int gained = strip(s, 'b', 'a', y, rest);
        return gained + strip(rest.toString(), 'a', 'b', x, new StringBuilder());
    }

    // Removes each `first` followed by `second` as it is found, left to right; what is left goes into kept.
    private int strip(String chars, char first, char second, int gain, StringBuilder kept) {
        int points = 0;
        for (char ch : chars.toCharArray()) {
            int top = kept.length() - 1;
            if (ch == second && top >= 0 && kept.charAt(top) == first) {
                kept.deleteCharAt(top);
                points += gain;
            } else {
                kept.append(ch);
            }
        }
        return points;
    }
}
