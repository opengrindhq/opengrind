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
        auto feasible = [&](int v) {
            vector<int> eligible;
            for (int i = 0; i < n; i++)
                if (highs[i] >= v) eligible.push_back(lows[i]);
            if ((int)eligible.size() < need) return false;
            sort(eligible.rbegin(), eligible.rend());
            long long extra = 0;
            for (int i = 0; i < need; i++) extra += max(0, v - eligible[i]);
            return base + extra <= budget;
        };
        int lo = 1, hi = *max_element(highs.begin(), highs.end());
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (feasible(mid)) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
