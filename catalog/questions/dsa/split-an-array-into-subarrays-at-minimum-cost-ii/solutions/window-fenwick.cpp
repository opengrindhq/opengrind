#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums, int k, int dist) {
        int m = (int)nums.size() - 1;
        vector<long long> values(nums.begin() + 1, nums.end());
        vector<int> order(m);
        for (int j = 0; j < m; j++) order[j] = j;
        sort(order.begin(), order.end(), [&](int x, int y) {
            if (values[x] != values[y]) return values[x] < values[y];
            return x < y;
        });
        vector<int> rank(m);
        for (int r = 0; r < m; r++) rank[order[r]] = r + 1;
        vector<int> count(m + 1, 0);
        vector<long long> total(m + 1, 0);
        auto update = [&](int j, int sign) {
            for (int i = rank[j]; i <= m; i += i & -i) {
                count[i] += sign;
                total[i] += sign * values[j];
            }
        };
        int need = k - 1;
        int highest = 1;
        while (highest * 2 <= m) highest *= 2;
        long long best = LLONG_MAX;
        for (int a = 0; a < m - dist; a++) {
            if (a == 0) {
                for (int j = 0; j <= dist; j++) update(j, 1);
            } else {
                update(a - 1, -1);
                update(a + dist, 1);
            }
            int pos = 0, got = 0;
            long long acc = 0;
            for (int step = highest; step > 0; step >>= 1) {
                int nxt = pos + step;
                if (nxt <= m && got + count[nxt] <= need) {
                    pos = nxt;
                    got += count[nxt];
                    acc += total[nxt];
                }
            }
            best = min(best, acc);
        }
        return nums[0] + best;
    }
};
