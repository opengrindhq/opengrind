#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFinalLength(vector<int>& nums) {
        int least = *min_element(nums.begin(), nums.end());
        int copies = 0;
        for (int x : nums) {
            // A value that leaves a remainder can keep shrinking the list until one value is left.
            if (x % least != 0) return 1;
            if (x == least) copies++;
        }
        return (copies + 1) / 2;
    }
};
