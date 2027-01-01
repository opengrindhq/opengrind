#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSneakyNumbers(vector<int>& nums) {
        unordered_set<int> seen;
        vector<int> sneaky;
        for (size_t i = 0; i < nums.size(); i++) {
            int value = nums[i];
            if (seen.count(value)) {
                sneaky.push_back(value);
            } else {
                seen.insert(value);
            }
        }
        return sneaky;
    }
};
