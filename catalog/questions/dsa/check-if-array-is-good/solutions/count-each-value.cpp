#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool isGood(vector<int>& nums) {
        int n = *max_element(nums.begin(), nums.end());
        if ((int)nums.size() != n + 1) return false;
        vector<int> counts(n + 1, 0);
        for (int x : nums) counts[x]++;
        for (int v = 1; v < n; v++) {
            if (counts[v] != 1) return false;
        }
        return counts[n] == 2;
    }
};
