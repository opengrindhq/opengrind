#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int divide(int dividend, int divisor) {
        bool negative = (dividend < 0) != (divisor < 0);
        long long a = dividend < 0 ? -(long long)dividend : dividend;
        long long b = divisor < 0 ? -(long long)divisor : divisor;
        // Doubled copies of the divisor that still fit, each with how many divisors it holds.
        vector<pair<long long, long long>> chunks;
        long long value = b, count = 1;
        while (value <= a) {
            chunks.push_back({value, count});
            value <<= 1;
            count <<= 1;
        }
        long long quotient = 0;
        long long left = a;
        for (int i = (int)chunks.size() - 1; i >= 0; i--) {
            long long chunk = chunks[i].first, copies = chunks[i].second;
            if (left >= chunk) {
                left -= chunk;
                quotient += copies;
            }
        }
        long long answer = negative ? -quotient : quotient;
        if (answer > 2147483647LL) return 2147483647;
        if (answer < -2147483648LL) return -2147483648;
        return (int)answer;
    }
};
