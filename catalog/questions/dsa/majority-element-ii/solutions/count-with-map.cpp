#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        int n = nums.size();
        unordered_map<int, int> counts;
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        vector<int> result;
        for (auto& [value, count] : counts) {
            int tripled = 3 * count;
            if (tripled > n) result.push_back(value);
        }
        return result;
    }
};
