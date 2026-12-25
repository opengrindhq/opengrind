#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestPerimeter(vector<int>& nums) {
        vector<int> sides = nums;
        sort(sides.begin(), sides.end());
        for (int i = (int)sides.size() - 1; i >= 2; i--) {
            int longest = sides[i];
            // The two sides just below are the longest partners this one can have.
            int shortest = sides[i - 2], mid = sides[i - 1];
            int total = shortest + mid;
            if (total > longest) return total + longest;
        }
        return 0;
    }
};
