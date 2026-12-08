#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostWindows(vector<int>& heights, int k) {
        const int size = 100000;
        vector<int> count(size + 1, 0);
        vector<long long> total(size + 1, 0);
        int n = heights.size();
        vector<int> result;
        long long windowSum = 0;
        int targetRank = (k + 1) / 2;
        for (int i = 0; i < n; i++) {
            int h = heights[i];
            for (int j = h; j <= size; j += j & -j) {
                count[j]++;
                total[j] += h;
            }
            windowSum += h;
            if (i >= k) {
                int old = heights[i - k];
                for (int j = old; j <= size; j += j & -j) {
                    count[j]--;
                    total[j] -= old;
                }
                windowSum -= old;
            }
            if (i >= k - 1) {
                int rank = targetRank;
                int pos = 0;
                for (int step = 1 << 16; step > 0; step >>= 1) {
                    int nxt = pos + step;
                    if (nxt <= size && count[nxt] < rank) {
                        pos = nxt;
                        rank -= count[nxt];
                    }
                }
                long long m = pos + 1;
                long long c = 0, s = 0;
                for (int j = (int)m; j > 0; j -= j & -j) {
                    c += count[j];
                    s += total[j];
                }
                result.push_back((int)(m * c - s + (windowSum - s) - m * (k - c)));
            }
        }
        return result;
    }
};
