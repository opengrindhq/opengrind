#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums, vector<int>& cost, int k) {
        const long long INF = 1000000000000000000LL;
        int n = nums.size();
        // prefix[b]: the sum of the first b numbers. total[b]: the sum of the first b costs.
        vector<long long> prefix(n + 1, 0), total(n + 1, 0);
        for (int j = 0; j < n; j++) {
            prefix[j + 1] = prefix[j] + nums[j];
            total[j + 1] = total[j] + cost[j];
        }
        // best[b]: the cheapest way to cut the first b numbers into exactly `pieces` pieces, INF when there is none.
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        long long answer = INF;
        for (int pieces = 1; pieces <= n; pieces++) {
            vector<long long> before = best;
            best.assign(n + 1, INF);
            for (int b = pieces; b <= n; b++) {
                // The last piece runs from cut a (after the first a numbers) to b, and all its costs share one rate.
                long long rate = prefix[b] + (long long)k * pieces;
                long long price = INF;
                for (int a = 0; a < b; a++) {
                    if (before[a] == INF) continue;
                    long long covered = total[b] - total[a];
                    price = min(price, before[a] + rate * covered);
                }
                best[b] = price;
            }
            answer = min(answer, best[n]);
        }
        return answer;
    }
};
