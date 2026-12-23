#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int splitArray(vector<int>& nums, int k) {
        // The largest number has to sit in some part, so no smaller cap can hold.
        int largest = *max_element(nums.begin(), nums.end());
        for (int cap = largest;; cap++) {
            vector<vector<int>> parts = fill(nums, cap);
            int needed = parts.size();
            if (needed <= k) {
                return cap;
            }
        }
    }

private:
    // Keep adding to the open part. Start a new one only when the next number would push it over the cap.
    vector<vector<int>> fill(const vector<int>& nums, int cap) {
        vector<vector<int>> parts(1);
        long long current = 0;
        for (int x : nums) {
            long long grown = current + x;
            if (grown > cap) {
                parts.push_back({x});
                current = x;
            } else {
                parts.back().push_back(x);
                current = grown;
            }
        }
        return parts;
    }
};
