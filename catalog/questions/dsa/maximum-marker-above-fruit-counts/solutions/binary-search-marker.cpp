#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMarker(vector<int>& counts, long long target) {
        int lo = 0, hi = *max_element(counts.begin(), counts.end());
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            long long taken = 0;
            for (int c : counts)
                if (c > mid) taken += c - mid;
            if (taken >= target) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
