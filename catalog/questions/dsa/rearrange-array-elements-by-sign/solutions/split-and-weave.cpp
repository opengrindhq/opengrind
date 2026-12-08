#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeArray(vector<int>& nums) {
        vector<int> positives, negatives;
        for (int x : nums) {
            if (x > 0) {
                positives.push_back(x);
            } else {
                negatives.push_back(x);
            }
        }
        // The counts are equal, so both lists run out together, and the positive always comes first.
        vector<int> result;
        result.reserve(nums.size());
        for (size_t i = 0; i < positives.size(); i++) {
            result.push_back(positives[i]);
            result.push_back(negatives[i]);
        }
        return result;
    }
};
