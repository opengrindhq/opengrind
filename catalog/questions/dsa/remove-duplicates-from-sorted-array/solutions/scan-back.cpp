#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeDuplicates(vector<int>& nums) {
        vector<int> kept;
        for (int value : nums) {
            if (find(kept.begin(), kept.end(), value) == kept.end()) {
                kept.push_back(value);
            }
        }
        return kept;
    }
};
