#include <vector>
using namespace std;

class Solution {
public:
    vector<int> missingRolls(vector<int>& rolls, int mean, int n) {
        int known = 0;
        for (int roll : rolls) known += roll;
        // The lost rolls must total this much for every roll together to average to mean.
        int needed = mean * ((int)rolls.size() + n) - known;
        if (needed < n || needed > 6 * n) return {};
        int base = needed / n, extra = needed % n;
        vector<int> result;
        for (int i = 0; i < n; i++) result.push_back(i < extra ? base + 1 : base);
        return result;
    }
};
