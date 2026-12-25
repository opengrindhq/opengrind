#include <vector>
using namespace std;

class Solution {
public:
    int maximizeSum(vector<int>& nums, int k) {
        vector<int> values = nums;
        int score = 0;
        for (int round = 0; round < k; round++) {
            // Find where the largest number in the list is now.
            int best = 0;
            for (int i = 1; i < (int)values.size(); i++) {
                if (values[i] > values[best]) {
                    best = i;
                }
            }
            int pick = values[best];
            score += pick;
            values[best] = pick + 1;
        }
        return score;
    }
};
