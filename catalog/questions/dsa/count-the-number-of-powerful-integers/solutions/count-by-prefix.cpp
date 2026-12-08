#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long numberOfPowerfulInt(long long start, long long finish, int limit, string s) {
        long long suffix = stoll(s);
        long long unit = 1;
        for (size_t i = 0; i < s.size(); i++) {
            unit *= 10;
        }
        long long width = limit + 1;
        auto countUpTo = [&](long long n) -> long long {
            if (n < suffix) {
                return 0;
            }
            string digits = to_string((n - suffix) / unit);
            long long total = 0;
            for (size_t i = 0; i < digits.size(); i++) {
                int d = digits[i] - '0';
                long long weight = 1;
                for (size_t k = i + 1; k < digits.size(); k++) {
                    weight *= width;
                }
                total += min<long long>(width, d) * weight;
                if (d > limit) {
                    return total;
                }
            }
            return total + 1;
        };
        return countUpTo(finish) - countUpTo(start - 1);
    }
};
