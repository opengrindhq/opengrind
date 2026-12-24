#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int deleteAndEarn(vector<int>& nums) {
        map<int, int> worth;  // all copies of a kept value earn
        for (int x : nums) worth[x] += x;
        vector<int> values;
        for (auto& entry : worth) values.push_back(entry.first);
        int n = values.size();
        int best = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            vector<int> chosen;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) chosen.push_back(values[i]);
            }
            int total = 0;
            for (int v : chosen) total += worth[v];
            // Two chosen values one apart would delete each other.
            bool clash = false;
            for (size_t i = 1; i < chosen.size(); i++) {
                if (chosen[i] - chosen[i - 1] == 1) clash = true;
            }
            if (clash) continue;
            best = max(best, total);
        }
        return best;
    }
};
