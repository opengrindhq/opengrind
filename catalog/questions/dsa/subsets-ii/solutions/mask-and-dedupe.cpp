#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> subsetsWithDup(vector<int>& nums) {
        int n = nums.size();
        // A vector has no built-in hash, so each subset is kept under its text.
        unordered_map<string, vector<int>> seen;
        for (int mask = 0; mask < (1 << n); mask++) {
            // One bit for each position: 1 takes the value there, 0 leaves it.
            vector<int> bits(n);
            for (int i = 0; i < n; i++) bits[i] = (mask >> i) & 1;
            vector<int> subset;
            for (int i = 0; i < n; i++) {
                if (bits[i]) subset.push_back(nums[i]);
            }
            // Sorted, so the same values picked from other positions give the same subset.
            sort(subset.begin(), subset.end());
            string key;
            for (int value : subset) key += to_string(value) + ",";
            seen[key] = subset;
        }
        vector<vector<int>> out;
        for (auto& entry : seen) out.push_back(entry.second);
        return out;
    }
};
