#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBeautifulIntegers(int low, int high, int k) {
        long long upToHigh = countUpTo(high, k);
        long long belowLow = countUpTo(low - 1, k);
        return (int)(upToHigh - belowLow);
    }

private:
    // Added to gap, so that a negative one can be an index.
    static const int OFFSET = 10;
    // memo[pos][rem][gap + OFFSET][begun], -1 where nothing is stored yet.
    using Memo = vector<vector<vector<vector<long long>>>>;

    // How many ways the places from pos on can finish a beautiful number.
    // rem: what the start leaves when divided by k. gap: its even digits minus its odd ones.
    // begun: a non-zero digit has appeared. tight: the start still matches limit.
    static long long go(const vector<int>& digits, int k, Memo& memo,
                        int pos, int rem, int gap, bool begun, bool tight) {
        if (pos == (int)digits.size()) {
            return (begun && gap == 0 && rem == 0) ? 1 : 0;
        }
        long long& stored = memo[pos][rem][gap + OFFSET][begun ? 1 : 0];
        bool seen = !tight && stored >= 0;
        if (seen) {
            return stored;
        }
        int top = tight ? digits[pos] : 9;
        long long total = 0;
        for (int d = 0; d <= top; d++) {
            bool stillTight = tight && d == top;
            if (!begun && d == 0) {
                total += go(digits, k, memo, pos + 1, 0, 0, false, stillTight);
            } else {
                int step = (d % 2 == 0) ? 1 : -1;
                total += go(digits, k, memo, pos + 1, (rem * 10 + d) % k, gap + step, true, stillTight);
            }
        }
        long long ways = total;
        if (!tight) {
            stored = ways;
        }
        return ways;
    }

    static long long countUpTo(int limit, int k) {
        if (limit <= 0) {
            return 0;
        }
        vector<int> digits;
        for (char ch : to_string(limit)) {
            digits.push_back(ch - '0');
        }
        Memo memo(digits.size() + 1,
                  vector<vector<vector<long long>>>(k, vector<vector<long long>>(2 * OFFSET + 1, vector<long long>(2, -1))));
        return go(digits, k, memo, 0, 0, 0, false, true);
    }
};
