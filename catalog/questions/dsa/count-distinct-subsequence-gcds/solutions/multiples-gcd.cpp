#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctGcds(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        vector<char> present(top + 1, 0);
        for (int x : nums) present[x] = 1;
        int count = 0;
        for (int d = 1; d <= top; d++) {
            vector<int> multiples;
            // Step through d, 2d, 3d, ... and keep the ones that are in nums.
            for (int m = d; m <= top; m += d) {
                if (present[m]) multiples.push_back(m);
            }
            int g = 0;  // stays 0 when there are none
            for (int m : multiples) g = gcd(g, m);
            if (g == d) count++;
        }
        return count;
    }
};
