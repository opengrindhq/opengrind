#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findGCD(vector<int>& nums) {
        int low = *min_element(nums.begin(), nums.end());
        int high = *max_element(nums.begin(), nums.end());
        for (int d = low; d > 0; d--) {
            int lowLeft = low % d;
            int highLeft = high % d;
            if (lowLeft == 0 && highLeft == 0) {
                return d;
            }
        }
        return 1;
    }
};
