#include <vector>
using namespace std;

class Solution {
public:
    bool canBeIncreasing(vector<int>& nums) {
        for (size_t skip = 0; skip < nums.size(); skip++) {
            vector<int> rest = nums;
            rest.erase(rest.begin() + skip);
            if (strictlyIncreasing(rest)) {
                return true;
            }
        }
        return false;
    }

private:
    bool strictlyIncreasing(const vector<int>& rest) {
        for (size_t j = 1; j < rest.size(); j++) {
            if (rest[j - 1] >= rest[j]) {
                return false;
            }
        }
        return true;
    }
};
