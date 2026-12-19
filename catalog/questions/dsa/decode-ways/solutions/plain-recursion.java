class Solution {
    public int numDecodings(String s) {
        return countFrom(s, 0);
    }

    // The ways to cut the digits from position i to the end.
    private int countFrom(String s, int i) {
        int n = s.length();
        if (i == n) {
            return 1;  // nothing is left: the cut is finished, which is one way
        }
        if (s.charAt(i) == '0') {
            return 0;  // no piece starts with 0
        }
        String piece = s.substring(i, i + 1);  // the first piece: one digit
        int alone = countFrom(s, i + 1);  // the ways if the first piece is one digit
        int total = alone;
        if (i + 1 < n && Integer.parseInt(s.substring(i, i + 2)) >= 10 && Integer.parseInt(s.substring(i, i + 2)) <= 26) {
            piece = s.substring(i, i + 2);  // or two digits, a code from 10 to 26
            int paired = countFrom(s, i + 2);  // the ways if it is the pair
            total += paired;
        }
        return total;
    }
}
