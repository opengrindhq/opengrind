#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        int n = nums.size();
        unordered_set<int> distinct(nums.begin(), nums.end());
        vector<int> result;
        for (int value : distinct) {
            int count = 0; // reads the whole list
            for (int other : nums) {
                if (other == value) count++;
            }
            int tripled = 3 * count;
            if (tripled > n) result.push_back(value);
        }
        return result;
    }
};
