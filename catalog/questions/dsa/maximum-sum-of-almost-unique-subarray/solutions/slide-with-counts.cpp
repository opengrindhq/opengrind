#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSum(vector<int>& nums, int m, int k) {
        unordered_map<int, int> counts;
        long long window = 0, best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            counts[nums[i]]++;
            window += nums[i];
            if (i >= k) {
                int y = nums[i - k];
                window -= y;
                if (--counts[y] == 0) counts.erase(y);
            }
            if (i >= k - 1 && (int)counts.size() >= m) best = max(best, window);
        }
        return best;
    }
};
