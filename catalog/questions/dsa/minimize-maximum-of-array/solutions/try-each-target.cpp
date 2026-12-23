#include <vector>
using namespace std;

class Solution {
public:
    int minimizeArrayValue(vector<int>& nums) {
        long long target = 0;
        while (true) {
            long long total = 0;
            bool fits = true;
            for (int size = 1; size <= (int)nums.size(); size++) {
                total += nums[size - 1];
                long long room = target * size;  // the most the first `size` values may hold between them
                if (total > room) {
                    fits = false;
                    break;
                }
            }
            if (fits) return (int)target;
            target++;
        }
    }
};
