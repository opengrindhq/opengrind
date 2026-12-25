#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int beautifulSubsets(vector<int>& nums, int k) {
        int n = nums.size();
        int count = 0;
        // Each mask is one subset: bit i says whether position i is in it.
        for (int mask = 1; mask < (1 << n); mask++) {
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) picked.push_back(nums[i]);
            }
            bool clash = hasClash(picked, k);
            if (!clash) count++;
        }
        return count;
    }

private:
    bool hasClash(const vector<int>& picked, int k) {
        for (size_t i = 0; i < picked.size(); i++) {
            for (size_t j = i + 1; j < picked.size(); j++) {
                if (abs(picked[i] - picked[j]) == k) return true;
            }
        }
        return false;
    }
};
