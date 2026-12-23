#include <vector>
using namespace std;

class Solution {
public:
    bool circularArrayLoop(vector<int>& nums) {
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            bool forward = nums[start] > 0;
            int nxt = start;
            for (int step = 1; step <= n; step++) {
                int cur = nxt;
                if ((nums[cur] > 0) != forward) break;
                nxt = ((cur + nums[cur]) % n + n) % n;
                if (nxt == cur) break;
                if (nxt == start) return true;
            }
        }
        return false;
    }
};
