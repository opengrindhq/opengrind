#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findTriplets(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int n = values.size();
        vector<vector<int>> result;
        for (int k = n - 1; k >= 2; k--) {
            int target = values[k] * values[k];
            int left = 0, right = k - 1;
            while (left < right) {
                int total = values[left] * values[left] + values[right] * values[right];
                if (total == target) {
                    result.push_back({values[left], values[right], values[k]});
                    left++;
                    right--;
                } else if (total < target) {
                    left++;
                } else {
                    right--;
                }
            }
        }
        return result;
    }
};
