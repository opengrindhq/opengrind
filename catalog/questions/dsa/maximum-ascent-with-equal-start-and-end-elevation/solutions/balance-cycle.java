class Solution {
    public int maxAscent(int days, int up, int down) {
        int g = gcd(up, down);
        long blockDays = (up + down) / g;
        long blockGain = (long) up * down / g;
        return (int) ((days / blockDays) * blockGain);
    }

    private int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
