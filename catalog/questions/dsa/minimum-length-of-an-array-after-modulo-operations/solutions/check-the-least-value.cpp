#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFinalLength(vector<int>& nums) {
        int least = *min_element(nums.begin(), nums.end());
        int copies = 0;
        for (int x : nums) {
            int left = x % least;
            // A remainder is less than every value here, so it can clear the whole list by itself.
            if (left != 0) return 1;
            if (x == least) copies++;
        }
        // Every value is a multiple of the least one, so only its copies matter: they pair up.
        return (copies + 1) / 2;
    }
};
