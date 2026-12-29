#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // sums[p] is the sum of the first p elements, so sums[n] is the total.
    vector<long long> sumsBefore(const vector<int>& arr) {
        vector<long long> sums(arr.size() + 1, 0);
        for (size_t p = 0; p < arr.size(); p++) sums[p + 1] = sums[p] + arr[p];
        return sums;
    }

    vector<int> workingSplits(const vector<long long>& sums) {
        int n = (int)sums.size() - 1;
        vector<int> working;
        for (int p = 1; p < n; p++) {
            if (2 * sums[p] == sums[n]) working.push_back(p);
        }
        return working;
    }

public:
    int waysToPartition(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> before = sumsBefore(nums);
        vector<int> working = workingSplits(before);
        int best = working.size();
        for (int i = 0; i < n; i++) {
            vector<int> changed = nums;
            changed[i] = k;
            vector<long long> after = sumsBefore(changed);
            working = workingSplits(after);
            best = max(best, (int)working.size());
        }
        return best;
    }
};
