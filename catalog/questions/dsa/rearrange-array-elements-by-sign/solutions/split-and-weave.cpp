#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeArray(vector<int>& nums) {
        vector<int> positives, negatives;
        for (size_t i = 0; i < nums.size(); i++) {
            if (nums[i] > 0) {
                positives.push_back(nums[i]);
            } else {
                negatives.push_back(nums[i]);
            }
        }
        // The counts are equal, so both lists run out together, and the positive always comes first.
        vector<int> result;
        for (size_t k = 0; k < positives.size(); k++) {
            result.push_back(positives[k]);
            result.push_back(negatives[k]);
        }
        return result;
    }
};
