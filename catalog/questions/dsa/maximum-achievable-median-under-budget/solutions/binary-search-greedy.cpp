#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMedian(vector<int>& lows, vector<int>& highs, int budget) {
        int n = lows.size();
        int need = (n + 1) / 2;
        long long base = accumulate(lows.begin(), lows.end(), 0LL);
        int lo = 1, hi = *max_element(highs.begin(), highs.end());
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            vector<int> reach;
            for (int i = 0; i < n; i++)
                if (highs[i] >= mid) reach.push_back(lows[i]);
            sort(reach.rbegin(), reach.rend());
            int count = reach.size();
            int picked = min(need, count);
            long long lift = 0;
            for (int i = 0; i < picked; i++) lift += max(0, mid - reach[i]);
            long long total = base + lift;
            if (count >= need && total <= budget) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
