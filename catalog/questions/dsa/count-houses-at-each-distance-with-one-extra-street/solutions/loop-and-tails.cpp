#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countPairsByDistance(int n, int x, int y) {
        int a = min(x, y), b = max(x, y);
        vector<long long> result(n, 0);
        if (a == b) {
            for (int k = 1; k <= n; k++) result[k - 1] = 2LL * (n - k);
            return result;
        }
        int loop = b - a + 1, half = loop / 2;
        vector<long long> around(half + 1, 0);
        for (int t = 1; t <= half; t++) around[t] = (2 * t < loop) ? 2 : 1;
        vector<long long> count(n + 4, 0);
        for (int t = 1; t <= half; t++) count[t] += (2 * t < loop) ? loop : loop / 2;
        for (int size : {a - 1, n - b}) {
            for (int d = 1; d <= size; d++) count[d] += 1;
            vector<long long> diff(n + 4, 0);
            for (int t = 1; t <= half; t++) {
                diff[t + 1] += around[t];
                diff[t + size + 1] -= around[t];
            }
            long long run = 0;
            for (int k = 0; k < n + 4; k++) {
                run += diff[k];
                count[k] += run;
            }
            for (int t = 1; t < size; t++) count[t] += size - t;
        }
        int aHang = a - 1, bHang = n - b;
        vector<long long> diff(n + 4, 0);
        for (int d1 = 1; d1 <= aHang; d1++) {
            diff[d1 + 2] += 1;
            diff[d1 + 2 + bHang] -= 1;
        }
        long long run = 0;
        for (int k = 0; k < n + 4; k++) {
            run += diff[k];
            count[k] += run;
        }
        for (int k = 1; k <= n; k++) result[k - 1] = 2 * count[k];
        return result;
    }
};
