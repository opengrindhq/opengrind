#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMaxMinDuplicates(vector<int>& nums) {
        map<int, int> counts;
        int greatest = nums[0], smallest = nums[0];
        for (int value : nums) {
            int copies = counts[value] + 1;
            counts[value] = copies;
            greatest = max(greatest, value);
            smallest = min(smallest, value);
        }
        vector<int> duplicates;
        for (const auto& entry : counts) {
            if (entry.second > 1) duplicates.push_back(entry.first);
        }
        vector<vector<int>> result;
        result.push_back({greatest, smallest});
        result.push_back(duplicates);
        return result;
    }
};
