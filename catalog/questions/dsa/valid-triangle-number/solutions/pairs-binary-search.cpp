#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int triangleNumber(vector<int>& nums) {
        vector<int> sides = nums;
        sort(sides.begin(), sides.end());
        int n = sides.size();
        int count = 0;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int total = sides[i] + sides[j];
                // The first position whose length is too long. Those after j and before it close a triangle.
                int end = lower_bound(sides.begin(), sides.end(), total) - sides.begin();
                int found = max(0, end - (j + 1));
                count += found;
            }
        }
        return count;
    }
};
