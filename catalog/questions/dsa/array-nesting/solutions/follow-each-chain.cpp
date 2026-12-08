#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int arrayNesting(vector<int>& nums) {
        int n = nums.size();
        vector<bool> passed(n, false);
        int best = 0;
        for (int start = 0; start < n; start++) {
            if (passed[start]) continue;
            int size = 0;
            int x = start;
            while (!passed[x]) {
                passed[x] = true;
                size++;
                x = nums[x];
            }
            best = max(best, size);
        }
        return best;
    }
};
