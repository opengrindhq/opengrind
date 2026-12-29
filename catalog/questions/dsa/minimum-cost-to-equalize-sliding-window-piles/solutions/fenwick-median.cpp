#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostWindows(vector<int>& heights, int k) {
        int n = heights.size();
        int size = *max_element(heights.begin(), heights.end());
        vector<int> count(size + 1, 0);        // Fenwick tree: how many of the window's piles each block holds
        vector<long long> total(size + 1, 0);  // Fenwick tree: how many dominoes those piles have
        long long windowSum = 0;
        int rank = (k + 1) / 2;
        int topStep = 1;
        while (topStep * 2 <= size) topStep *= 2;
        vector<int> result;
        for (int i = 0; i < n; i++) {
            int entering = heights[i];
            for (int j = entering; j <= size; j += j & -j) {
                count[j]++;
                total[j] += entering;
            }
            windowSum += entering;
            int start = i - k + 1;
            if (start > 0) {
                int leaving = heights[start - 1];
                for (int j = leaving; j <= size; j += j & -j) {
                    count[j]--;
                    total[j] -= leaving;
                }
                windowSum -= leaving;
            }
            if (start >= 0) {
                // Skip every block that ends before the middle pile.
                int need = rank;
                int pos = 0;
                for (int step = topStep; step > 0; step >>= 1) {
                    int nxt = pos + step;
                    if (nxt <= size && count[nxt] < need) {
                        pos = nxt;
                        need -= count[nxt];
                    }
                }
                long long level = pos + 1;
                // Price the piles at or below the level, then the piles above it.
                long long lowCount = 0, lowSum = 0;
                for (int j = (int)level; j > 0; j -= j & -j) {
                    lowCount += count[j];
                    lowSum += total[j];
                }
                long long highCount = k - lowCount;
                long long highSum = windowSum - lowSum;
                long long raiseCost = level * lowCount - lowSum;
                long long lowerCost = highSum - level * highCount;
                long long cost = raiseCost + lowerCost;
                result.push_back((int)cost);
            }
        }
        return result;
    }
};
