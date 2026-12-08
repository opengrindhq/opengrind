#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxGcdPair(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        vector<int> count(top + 1, 0);
        for (int x : nums) count[x]++;
        for (int d = top; d >= 1; d--) {
            int total = 0;
            for (int m = d; m <= top; m += d) {
                total += count[m];
                if (total >= 2) break;
            }
            if (total >= 2) return d;
        }
        return 1;
    }
};
