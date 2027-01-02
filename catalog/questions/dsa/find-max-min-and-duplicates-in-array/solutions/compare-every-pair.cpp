#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMaxMinDuplicates(vector<int>& nums) {
        int greatest = nums[0], smallest = nums[0];
        vector<int> duplicates;
        for (size_t i = 0; i < nums.size(); i++) {
            int value = nums[i];
            greatest = max(greatest, value);
            smallest = min(smallest, value);
            bool found = false;
            for (size_t j = i + 1; j < nums.size(); j++) {
                if (nums[j] == value) found = true;
            }
            if (found && find(duplicates.begin(), duplicates.end(), value) == duplicates.end()) {
                duplicates.push_back(value);
            }
        }
        sort(duplicates.begin(), duplicates.end());
        vector<vector<int>> result;
        result.push_back({greatest, smallest});
        result.push_back(duplicates);
        return result;
    }
};
