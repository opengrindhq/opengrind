#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualEnds(long long low, long long high) {
        return countUpTo(high) - countUpTo(low - 1);
    }

private:
    // Count numbers in [1, n] whose first and last digits match.
    long long countUpTo(long long n) {
        if (n <= 0) return 0;
        string s = to_string(n);
        int len = s.size();
        long long total = 0;
        for (int d = 1; d <= len; d++) {
            string bound = (d == len) ? s : string(d, '9');
            // One count for each first digit, 1 to 9.
            vector<long long> counts;
            for (int a = 1; a <= 9; a++) counts.push_back(countWithEnds(bound, d, a));
            for (long long ways : counts) total += ways;
        }
        return total;
    }

    // Strings of d digits, at most bound, that start and end with digit a.
    long long countWithEnds(const string& bound, int d, int a) {
        long long ways = 0;
        for (int i = 0; i < d; i++) {
            int top = bound[i] - '0';
            long long completions = 1;
            for (int j = i + 1; j < d - 1; j++) completions *= 10;
            if (i == 0 || i == d - 1) {
                if (a < top) ways += completions;
                if (a != top) return ways;
            } else {
                ways += top * completions;
            }
        }
        return ways + 1;
    }
};
