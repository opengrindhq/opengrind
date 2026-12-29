class Solution {
    public long numberOfWays(String s) {
        long zerosTotal = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '0') zerosTotal++;
        }
        long onesTotal = s.length() - zerosTotal;
        long zerosSeen = 0, onesSeen = 0, ways = 0;
        for (char ch : s.toCharArray()) {
            long before, after;
            if (ch == '1') {
                // A middle one needs a zero on each side.
                before = zerosSeen;
                after = zerosTotal - zerosSeen;
                onesSeen++;
            } else {
                // A middle zero needs a one on each side.
                before = onesSeen;
                after = onesTotal - onesSeen;
                zerosSeen++;
            }
            long picks = before * after;
            ways += picks;
        }
        return ways;
    }
}
