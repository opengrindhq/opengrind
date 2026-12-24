class Solution {
public:
    int hammingDistance(int x, int y) {
        // Compare the last digits of the two numbers, drop them, and go on until neither number has a 1 left.
        int distance = 0;
        while (x > 0 || y > 0) {
            int xDigit = x & 1;
            int yDigit = y & 1;
            int differs = xDigit != yDigit ? 1 : 0;
            distance += differs;
            x >>= 1;
            y >>= 1;
        }
        return distance;
    }
};
