#include <vector>
using namespace std;

class Solution {
public:
    bool circularArrayLoop(vector<int>& nums) {
        int n = nums.size();
        // The start of the walk that reached each index first, or -1 if no walk has.
        vector<int> owner(n, -1);
        for (int start = 0; start < n; start++) {
            if (owner[start] != -1) continue;
            bool forward = nums[start] > 0;
            int cur = start;
            while (true) {
                if (owner[cur] == start) return true;
                if (owner[cur] != -1 || (nums[cur] > 0) != forward) break;
                owner[cur] = start;
                int nxt = ((cur + nums[cur]) % n + n) % n;
                if (nxt == cur) break;
                cur = nxt;
            }
        }
        return false;
    }
};
