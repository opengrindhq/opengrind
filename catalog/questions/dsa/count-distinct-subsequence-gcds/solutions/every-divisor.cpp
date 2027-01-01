#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctGcds(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        int count = 0;
        for (int d = 1; d <= top; d++) {
            vector<int> multiples;
            // Scan the whole array for the values divisible by d.
            for (int x : nums) {
                if (x % d == 0) multiples.push_back(x);
            }
            int g = 0;  // stays 0 when there are none
            for (int m : multiples) g = gcd(g, m);
            if (g == d) count++;
        }
        return count;
    }
};
