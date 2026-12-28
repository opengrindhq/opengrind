#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPowers(vector<int>& nums, int k) {
        total = 0;
        vector<int> group;
        choose(nums, k, 0, group);
        return int(total);
    }

private:
    static const long long MOD = 1000000007LL;
    long long total = 0;

    void choose(const vector<int>& nums, int k, int start, vector<int>& group) {
        if (int(group.size()) == k) {
            vector<int> ordered = group;
            sort(ordered.begin(), ordered.end());
            int power = INT_MAX;
            for (int i = 0; i < k - 1; i++) power = min(power, ordered[i + 1] - ordered[i]);
            total = (total + power) % MOD;
            return;
        }
        for (int i = start; i < int(nums.size()); i++) {
            group.push_back(nums[i]);
            choose(nums, k, i + 1, group);
            group.pop_back();
        }
    }
};
