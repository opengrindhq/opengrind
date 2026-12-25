#include <vector>
using namespace std;

class Solution {
public:
    vector<int> missingRolls(vector<int>& rolls, int mean, int n) {
        // The average fixes the total of every roll together, so it fixes what the lost rolls add up to.
        int total = mean * ((int)rolls.size() + n);
        int known = 0;
        for (int roll : rolls) known += roll;
        int needed = total - known;
        // n dice show at least n (all ones) and at most 6 * n (all sixes).
        if (needed < n || needed > 6 * n) return {};
        vector<int> result;
        // Every lost roll gets the same share; the first `extra` of them get one more.
        int base = needed / n, extra = needed % n;
        for (int i = 0; i < n; i++) result.push_back(i < extra ? base + 1 : base);
        return result;
    }
};
