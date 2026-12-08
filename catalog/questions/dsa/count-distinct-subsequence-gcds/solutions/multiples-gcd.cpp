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
            int g = 0;
            for (int m = d; m <= top; m += d) {
                if (present[m]) g = gcd(g, m);
            }
            if (g == d) count++;
        }
        return count;
    }
};
