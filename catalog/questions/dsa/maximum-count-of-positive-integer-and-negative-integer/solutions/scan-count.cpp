#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumCount(vector<int>& nums) {
        int positives = 0;
        int negatives = 0;
        for (int value : nums) {
            if (value > 0) positives++;
            else if (value < 0) negatives++;
        }
        return max(positives, negatives);
    }
};
