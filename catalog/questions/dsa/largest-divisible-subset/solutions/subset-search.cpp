#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestDivisibleSubset(vector<int>& nums) {
        int n = nums.size();
        vector<int> best;
        // Each bit of mask says whether that number is in the subset.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> combo;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) combo.push_back(nums[i]);
            }
            if (combo.size() > best.size() && everyPairDivides(combo)) best = combo;
        }
        return best;
    }

private:
    bool everyPairDivides(const vector<int>& combo) {
        for (size_t i = 0; i < combo.size(); i++) {
            for (size_t j = i + 1; j < combo.size(); j++) {
                int a = combo[i], b = combo[j];
                if (a % b != 0 && b % a != 0) return false;
            }
        }
        return true;
    }
};
