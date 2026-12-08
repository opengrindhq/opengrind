#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> divideArray(vector<int>& nums, int k) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        vector<vector<int>> groups;
        for (size_t i = 0; i < values.size(); i += 3) {
            // Sorted, the group holding the smallest value is the three smallest; if any split works, this one does.
            if (values[i + 2] - values[i] > k) return {};
            groups.push_back({values[i], values[i + 1], values[i + 2]});
        }
        return groups;
    }
};
