class Solution {
    public long numberOfWays(String s) {
        long zerosTotal = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '0') zerosTotal++;
        }
        long onesTotal = s.length() - zerosTotal;
        long zerosSeen = 0, onesSeen = 0, ways = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') {
                // A middle one needs a zero on each side.
                ways += zerosSeen * (zerosTotal - zerosSeen);
                onesSeen++;
            } else {
                // A middle zero needs a one on each side.
                ways += onesSeen * (onesTotal - onesSeen);
                zerosSeen++;
            }
        }
        return ways;
    }
}
