#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minIncrementOperations(vector<int>& nums, int k) {
        int n = nums.size();
        // best[i]: the least total when entry i is picked and every run of three before it already has a pick.
        // Picking an entry means raising it to exactly k, or leaving it alone if it is there already.
        vector<long long> best(n, 0);
        for (int i = 0; i < n; i++) {
            long long cost = max(0, k - nums[i]);
            long long total;
            if (i <= 2) {
                total = cost; // no run of three fits before i, so no earlier pick is needed
            } else {
                long long cheapest = min({best[i - 3], best[i - 2], best[i - 1]});
                total = cheapest + cost;
            }
            best[i] = total;
        }
        // The last run of three needs a pick too, so the last pick is in one of the last three places.
        long long answer = min({best[n - 3], best[n - 2], best[n - 1]});
        return answer;
    }
};
