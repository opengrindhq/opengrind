#include <vector>
using namespace std;

class Solution {
public:
    int countLongestIncreasing(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0, count = 0;
        for (unsigned long long mask = 1; mask < (1ULL << n); mask++) {
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) picked.push_back(nums[i]);
            }
            bool rising = true;
            for (size_t i = 0; i + 1 < picked.size(); i++) {
                if (picked[i] >= picked[i + 1]) rising = false;
            }
            if (!rising) continue;
            if ((int)picked.size() > best) {
                best = (int)picked.size();
                count = 1;
            } else if ((int)picked.size() == best) {
                count++;
            }
        }
        return count;
    }
};
