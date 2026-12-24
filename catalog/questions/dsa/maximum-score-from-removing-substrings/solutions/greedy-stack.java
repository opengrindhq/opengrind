class Solution {
    public int maximumGain(String s, int x, int y) {
        // Strip the pair worth more first. Then strip the other pair from what is left.
        StringBuilder rest = new StringBuilder();
        int gained, more;
        if (x >= y) {
            gained = strip(s, 'a', 'b', x, rest);
            more = strip(rest.toString(), 'b', 'a', y, new StringBuilder());
        } else {
            gained = strip(s, 'b', 'a', y, rest);
            more = strip(rest.toString(), 'a', 'b', x, new StringBuilder());
        }
        return gained + more;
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
