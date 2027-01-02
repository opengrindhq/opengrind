class Solution {
public:
    int maxAscent(int days, int up, int down) {
        int a = up, b = down;
        while (b > 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        int g = a;  // the greatest common divisor
        long long ups = down / g;   // ascending days in one block
        long long downs = up / g;   // descending days in one block
        long long blockDays = ups + downs;
        long long blockGain = ups * up;
        long long blocks = days / blockDays;
        long long total = blocks * blockGain;
        return (int)total;
    }
};
