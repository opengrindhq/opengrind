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
            // kept from head on holds the cuts that can still win, earliest first. Seen as a line over the rate, cut a
            // starts at before[a] and climbs by the cost after it, so a later cut climbs more slowly.
            vector<int> kept;
            size_t head = 0;
            for (int b = pieces; b <= n; b++) {
                int a = b - 1;
                if (before[a] < INF) {
                    while (kept.size() - head >= 2) {
                        int first = kept[kept.size() - 2], middle = kept.back();
                        long long extraMiddle = before[middle] - before[first], savedMiddle = total[middle] - total[first];
                        long long extraNew = before[a] - before[middle], savedNew = total[a] - total[middle];
                        // Middle beats first from rate extraMiddle / savedMiddle, and a beats middle from
                        // extraNew / savedNew. Multiplied out, so nothing is rounded. Every total stays below
                        // 2 * 10^12 and every saving below 10^6 + 1, so the products fit in 64 bits.
                        if (extraNew * savedMiddle > extraMiddle * savedNew) break;
                        kept.pop_back();
                    }
                    kept.push_back(a);
                }
                // The rate only rises with b, so a cut that falls behind never leads again.
                long long rate = prefix[b] + (long long)k * pieces;
                while (kept.size() - head >= 2) {
                    int first = kept[head], second = kept[head + 1];
                    long long firstTotal = before[first] + rate * (total[b] - total[first]);
                    long long secondTotal = before[second] + rate * (total[b] - total[second]);
                    if (secondTotal > firstTotal) break;
                    head++;
                }
                int cut = kept[head];
                long long covered = total[b] - total[cut];
                long long price = before[cut] + rate * covered;
                best[b] = price;
            }
            answer = min(answer, best[n]);
        }
        return answer;
    }
};
