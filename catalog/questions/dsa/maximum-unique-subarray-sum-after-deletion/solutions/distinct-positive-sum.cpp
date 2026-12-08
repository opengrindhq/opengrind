#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums) {
        int best = *max_element(nums.begin(), nums.end());
        if (best <= 0) {
            return best;
        }
        set<int> positive;
        for (int value : nums) {
            if (value > 0) {
                positive.insert(value);
            }
        }
        int sum = 0;
        for (int value : positive) {
            sum += value;
        }
        return sum;
    }
};
