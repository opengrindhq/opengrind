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
            // Even the ending on its own is above n.
            if (n < suffix) {
                return 0;
            }
            // The largest leading part that keeps the number at most n.
            long long bound = (n - suffix) / unit;
            string digits = to_string(bound);
            long long total = 0;
            for (size_t i = 0; i < digits.size(); i++) {
                int d = digits[i] - '0';
                // A smaller allowed digit at this place leaves every later place free.
                long long smaller = min<long long>(width, d);
                long long free = 1;
                for (size_t k = i + 1; k < digits.size(); k++) {
                    free *= width;
                }
                long long added = smaller * free;
                total += added;
                if (d > limit) {
                    return total;
                }
            }
            // Every digit of the bound is allowed, so the bound itself counts.
            total += 1;
            return total;
        };
        long long high = countUpTo(finish);
        long long low = countUpTo(start - 1);
        long long answer = high - low;
        return answer;
    }
};
