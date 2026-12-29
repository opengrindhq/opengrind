#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSegmentEndSum(vector<int>& nums, vector<int>& targets) {
        const long long INF = 1LL << 60;
        int n = nums.size();
        // before[i]: least total for the first i numbers, cut into the pieces handled so far
        vector<long long> before(n + 1, INF);
        before[0] = 0;
        for (int t : targets) {
            vector<long long> after(n + 1, INF);
            vector<int> ands;  // ands[start]: the AND of nums[start..end]
            for (int end = 0; end < n; end++) {
                int x = nums[end];
                ands.push_back(x);
                long long cheapest = INF;
                for (int start = 0; start <= end; start++) {
                    ands[start] &= x;
                    if (ands[start] == t) cheapest = min(cheapest, before[start]);
                }
                // this piece ends at nums[end], so it is worth x
                if (cheapest < INF) {
                    long long total = cheapest + x;
                    after[end + 1] = total;
                }
            }
            before = after;
        }
        return before[n] < INF ? (int)before[n] : -1;
    }
};
