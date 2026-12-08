#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums, vector<int>& cost, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0), total(n + 1, 0);
        for (int j = 0; j < n; j++) {
            prefix[j + 1] = prefix[j] + nums[j];
            total[j + 1] = total[j] + cost[j];
        }
        // best[b]: the cheapest split of the first b numbers into exactly `pieces` pieces, -1 when impossible.
        vector<long long> best(n + 1, -1);
        best[0] = 0;
        long long answer = -1;
        for (int pieces = 1; pieces <= n; pieces++) {
            // Each earlier cut a is a line with slope -total[a] and height best[a], read at x = prefix[b] + k * pieces.
            // Every value stays below 2 * 10^12, so the 64-bit products in the hull test cannot overflow.
            vector<pair<long long, long long>> lines;
            size_t head = 0;
            vector<long long> fresh(n + 1, -1);
            for (int b = pieces; b <= n; b++) {
                int a = b - 1;
                if (best[a] >= 0) {
                    long long m = -total[a], q = best[a];
                    while (lines.size() - head >= 2) {
                        long long m1 = lines[lines.size() - 2].first, q1 = lines[lines.size() - 2].second;
                        long long m2 = lines.back().first, q2 = lines.back().second;
                        if ((q - q2) * (m1 - m2) <= (q2 - q1) * (m2 - m)) lines.pop_back();
                        else break;
                    }
                    lines.push_back({m, q});
                }
                long long x = prefix[b] + (long long)k * pieces;
                while (lines.size() - head >= 2 &&
                       lines[head].first * x + lines[head].second >= lines[head + 1].first * x + lines[head + 1].second) {
                    head++;
                }
                fresh[b] = lines[head].first * x + lines[head].second + x * total[b];
            }
            best = fresh;
            if (best[n] >= 0 && (answer < 0 || best[n] < answer)) answer = best[n];
        }
        return answer;
    }
};
