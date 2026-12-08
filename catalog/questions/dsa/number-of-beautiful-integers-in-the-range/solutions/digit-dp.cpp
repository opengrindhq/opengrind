#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBeautifulIntegers(int low, int high, int k) {
        return (int)(countUpTo(high, k) - countUpTo(low - 1, k));
    }

private:
    // memo[pos][rem][balance + 10][started] holds counts for prefixes already below the limit.
    static long long go(const vector<int>& digits, int k, vector<vector<vector<vector<long long>>>>& memo,
                        int pos, int rem, int balance, bool started, bool tight) {
        if (pos == (int)digits.size()) {
            return (started && balance == 0 && rem == 0) ? 1 : 0;
        }
        int startedIndex = started ? 1 : 0;
        if (!tight && memo[pos][rem][balance + 10][startedIndex] >= 0) {
            return memo[pos][rem][balance + 10][startedIndex];
        }
        int top = tight ? digits[pos] : 9;
        long long total = 0;
        for (int d = 0; d <= top; d++) {
            bool stillTight = tight && d == top;
            if (!started && d == 0) {
                total += go(digits, k, memo, pos + 1, 0, 0, false, stillTight);
            } else {
                int step = (d % 2 == 0) ? 1 : -1;
                total += go(digits, k, memo, pos + 1, (rem * 10 + d) % k, balance + step, true, stillTight);
            }
        }
        if (!tight) {
            memo[pos][rem][balance + 10][startedIndex] = total;
        }
        return total;
    }

    static long long countUpTo(int limit, int k) {
        if (limit <= 0) {
            return 0;
        }
        vector<int> digits;
        for (char c : to_string(limit)) {
            digits.push_back(c - '0');
        }
        int length = (int)digits.size();
        vector<vector<vector<vector<long long>>>> memo(
            length + 1,
            vector<vector<vector<long long>>>(k, vector<vector<long long>>(21, vector<long long>(2, -1))));
        return go(digits, k, memo, 0, 0, 0, false, true);
    }
};
