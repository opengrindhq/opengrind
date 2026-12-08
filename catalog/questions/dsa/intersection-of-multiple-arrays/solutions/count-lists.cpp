#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersection(vector<vector<int>>& nums) {
        vector<int> counts(1001, 0);
        for (const auto& values : nums) {
            for (int v : values) {
                counts[v]++;
            }
        }
        // Values are distinct within a list, so a count equal to the number of lists means "in every list".
        vector<int> result;
        for (int v = 1; v <= 1000; v++) {
            if (counts[v] == (int)nums.size()) {
                result.push_back(v);
            }
        }
        return result;
    }
};
