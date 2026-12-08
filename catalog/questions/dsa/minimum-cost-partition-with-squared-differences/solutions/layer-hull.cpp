#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPartitionCost(vector<int>& positions, vector<int>& fees, int k) {
        int n = positions.size();
        const long long INF = LLONG_MAX / 4;
        vector<long long> prev(n + 1, INF), cur(n + 1, INF);
        prev[0] = 0;
        long long best = INF;
        int layers = min(k, n);
        // Lines have strictly decreasing slopes. Lines before `head` are never the minimum again.
        vector<long long> slopes(n), icepts(n);
        for (int g = 0; g < layers; g++) {
            fill(cur.begin(), cur.end(), INF);
            int size = 0, head = 0;
            for (int i = 1; i <= n; i++) {
                int s = i - 1;
                if (prev[s] < INF) {
                    long long slope = -2LL * positions[s];
                    long long icept = prev[s] + fees[s] + 1LL * positions[s] * positions[s];
                    bool keep = true;
                    if (size > head && slopes[size - 1] == slope) {
                        if (icepts[size - 1] <= icept) keep = false;
                        else size--;
                    }
                    if (keep) {
                        while (size - head >= 2 && useless(slopes[size - 2], icepts[size - 2],
                                                           slopes[size - 1], icepts[size - 1], slope, icept)) {
                            size--;
                        }
                        slopes[size] = slope;
                        icepts[size] = icept;
                        size++;
                    }
                }
                if (size > head) {
                    long long x = positions[i - 1];
                    while (size - head >= 2 &&
                           slopes[head + 1] * x + icepts[head + 1] <= slopes[head] * x + icepts[head]) {
                        head++;
                    }
                    cur[i] = slopes[head] * x + icepts[head] + x * x;
                }
            }
            swap(prev, cur);
            best = min(best, prev[n]);
        }
        return (int)best;
    }

private:
    static bool useless(long long m1, long long c1, long long m2, long long c2, long long m3, long long c3) {
        return (c3 - c1) * (m1 - m2) <= (c2 - c1) * (m1 - m3);
    }
};
