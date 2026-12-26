#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int reductionOperations(vector<int>& input) {
        // Make the moves exactly as the statement describes, one at a time.
        vector<int> nums(input);
        int moves = 0;
        while (true) {
            int largest = *max_element(nums.begin(), nums.end());
            int smallest = *min_element(nums.begin(), nums.end());
            if (smallest == largest) {
                return moves;
            }
            int i = find(nums.begin(), nums.end(), largest) - nums.begin();
            int nextValue = smallest;
            for (int v : nums) {
                if (v < largest) {
                    nextValue = max(nextValue, v);
                }
            }
            nums[i] = nextValue;
            moves++;
        }
    }
};
