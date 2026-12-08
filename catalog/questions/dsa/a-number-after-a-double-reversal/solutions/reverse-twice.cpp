class Solution {
public:
    bool isSameAfterReversals(int num) {
        long long first = 0;
        for (long long x = num; x > 0; x /= 10) {
            first = first * 10 + x % 10;
        }
        long long second = 0;
        for (long long x = first; x > 0; x /= 10) {
            second = second * 10 + x % 10;
        }
        return second == num;
    }
};
