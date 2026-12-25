#include <vector>
using namespace std;

class Solution {
public:
    long long countBadPairs(vector<int>& nums) {
        long long bad = 0;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int positionGap = j - i;
                int valueGap = nums[j] - nums[i];
                if (positionGap != valueGap) bad++;
            }
        }
        return bad;
    }
};
