#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSteppingNumbers(string low, string high) {
        const long long MOD = 1000000007LL;
        // The range includes both ends, so low is added back when it is stepping itself.
        long long upToHigh = countUpTo(high);
        long long upToLow = countUpTo(low);
        int addBack = isStepping(low) ? 1 : 0;
        long long answer = upToHigh - upToLow + addBack;
        return (int)(((answer % MOD) + MOD) % MOD);
    }

private:
    bool isStepping(const string& text) {
        for (size_t i = 0; i + 1 < text.size(); i++) {
            if (abs(text[i] - text[i + 1]) != 1) return false;
        }
        return true;
    }

    // Stepping numbers from 1 up to bound, both included.
    long long countUpTo(const string& bound) {
        vector<long long> memo((bound.size() + 1) * 44, -1);
        return walk(bound, 0, -1, true, false, memo);
    }

    // last is the digit placed before pos (-1 if none yet). tight means the digits so far equal the bound.
    long long walk(const string& bound, int pos, int last, bool tight, bool started, vector<long long>& memo) {
        const long long MOD = 1000000007LL;
        int n = (int)bound.size();
        if (pos == n) return started ? 1 : 0;
        int key = ((pos * 11 + (last + 1)) * 2 + (tight ? 1 : 0)) * 2 + (started ? 1 : 0);
        if (memo[key] >= 0) return memo[key];
        int top = tight ? bound[pos] - '0' : 9;
        long long total = 0;
        for (int d = 0; d <= top; d++) {
            bool stillTight = tight && d == top;
            if (!started) {
                if (d == 0) {
                    total += walk(bound, pos + 1, -1, stillTight, false, memo);
                } else {
                    total += walk(bound, pos + 1, d, stillTight, true, memo);
                }
            } else if (abs(d - last) == 1) {
                total += walk(bound, pos + 1, d, stillTight, true, memo);
            }
        }
        total %= MOD;
        memo[key] = total;
        return total;
    }
};
