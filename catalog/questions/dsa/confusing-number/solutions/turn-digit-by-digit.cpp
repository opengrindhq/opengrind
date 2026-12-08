class Solution {
public:
    bool confusingNumber(int n) {
        // Turned value of each digit, or -1 when the digit can't be turned.
        int flipped[10] = {0, 1, -1, -1, -1, -1, 9, -1, 8, 6};
        long long turned = 0;
        int rest = n;
        while (rest > 0) {
            int digit = rest % 10;
            if (flipped[digit] < 0) return false;
            // The last digit of n becomes the first digit of the turned number.
            turned = turned * 10 + flipped[digit];
            rest /= 10;
        }
        return turned != n;
    }
};
