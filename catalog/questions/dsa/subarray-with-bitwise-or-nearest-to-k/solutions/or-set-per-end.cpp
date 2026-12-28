#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDifference(vector<int>& nums, int k) {
        int best = INT_MAX;
        vector<int> ors;  // distinct ORs of the parts ending at the current number, shortest part first
        for (int x : nums) {
            vector<int> longer = {x};  // x alone, then every earlier part with x added
            for (int v : ors) longer.push_back(v | x);
            ors.clear();
            for (int w : longer) {
                // A longer part only gains bits, so equal values sit side by side.
                if (ors.empty() || w != ors.back()) ors.push_back(w);
            }
            for (int w : ors) {
                int gap = abs(k - w);
                best = min(best, gap);
            }
        }
        return best;
    }
};
