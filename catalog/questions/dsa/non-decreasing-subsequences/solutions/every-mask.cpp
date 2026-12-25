#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findSubsequences(vector<int>& nums) {
        int n = nums.size();
        // A vector has no built-in hash, so each run is kept under its text.
        unordered_map<string, vector<int>> found;
        for (int mask = 0; mask < (1 << n); mask++) {
            // One bit for each position: 1 takes the entry there, 0 leaves it.
            vector<int> bits(n);
            for (int i = 0; i < n; i++) bits[i] = mask >> i & 1;
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if (bits[i]) picked.push_back(nums[i]);
            }
            if (picked.size() >= 2 && is_sorted(picked.begin(), picked.end())) {
                string key;
                for (int value : picked) key += to_string(value) + ",";
                found[key] = picked;
            }
        }
        vector<vector<int>> runs;
        for (auto& entry : found) runs.push_back(entry.second);
        return runs;
    }
};
