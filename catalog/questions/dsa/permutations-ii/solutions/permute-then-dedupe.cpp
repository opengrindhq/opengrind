#include <algorithm>
#include <numeric>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> permuteUnique(vector<int>& nums) {
        unordered_set<string> seen;
        vector<vector<int>> result;
        // Order the positions, not the values, so equal values still count as separate copies.
        vector<int> order(nums.size());
        iota(order.begin(), order.end(), 0);
        do {
            vector<int> p;
            string key;
            for (int i : order) {
                p.push_back(nums[i]);
                key += to_string(nums[i]) + ",";
            }
            if (seen.insert(key).second) {
                result.push_back(p);
            }
        } while (next_permutation(order.begin(), order.end()));
        return result;
    }
};
