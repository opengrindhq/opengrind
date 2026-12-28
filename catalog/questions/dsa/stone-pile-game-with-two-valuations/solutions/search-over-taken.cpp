#include <algorithm>
#include <climits>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int stonePileResult(vector<int>& aliceValues, vector<int>& bobValues) {
        int result = lead(0, true, aliceValues, bobValues);
        return (result > 0) - (result < 0);
    }

private:
    unordered_map<int, int> memo;

    // The mover's points minus the other player's, from the stones still in the pile, with best play.
    int lead(int taken, bool aliceToMove, vector<int>& aliceValues, vector<int>& bobValues) {
        auto known = memo.find(taken);
        if (known != memo.end()) return known->second;
        vector<int>& values = aliceToMove ? aliceValues : bobValues;
        int best = INT_MIN;
        for (int i = 0; i < (int)values.size(); i++) {
            if (taken >> i & 1) continue;
            int gain = values[i];
            int reply = lead(taken | 1 << i, !aliceToMove, aliceValues, bobValues);  // the other player's lead after this take
            best = max(best, gain - reply);
        }
        if (best == INT_MIN) best = 0;  // no stones left
        return memo[taken] = best;
    }
};
