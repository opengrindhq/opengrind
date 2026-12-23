class Solution {
public:
    int divide(int dividend, int divisor) {
        bool negative = (dividend < 0) != (divisor < 0);
        long long a = dividend < 0 ? -(long long)dividend : dividend;
        long long b = divisor < 0 ? -(long long)divisor : divisor;
        long long quotient = 0;
        while (a >= b) {
            a -= b;
            quotient += 1;
        }
        long long answer = negative ? -quotient : quotient;
        if (answer > 2147483647LL) return 2147483647;
        if (answer < -2147483648LL) return -2147483648;
        return (int)answer;
    }
};
