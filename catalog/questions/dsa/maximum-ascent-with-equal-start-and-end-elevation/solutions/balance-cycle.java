class Solution {
    public int maxAscent(int days, int up, int down) {
        int a = up, b = down;
        while (b > 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        int g = a; // the greatest common divisor
        long ups = down / g;   // ascending days in one block
        long downs = up / g;   // descending days in one block
        long blockDays = ups + downs;
        long blockGain = ups * up;
        long blocks = days / blockDays;
        long total = blocks * blockGain;
        return (int) total;
    }
}
