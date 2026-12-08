#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxProfit(vector<int>& arr, int m) {
        long long hi = *max_element(arr.begin(), arr.end());
        long long lo = 1;
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;
            long long count = 0;
            for (int a : arr) if (a >= mid) count += a - mid + 1;
            if (count >= m) lo = mid; else hi = mid - 1;
        }
        long long t = lo, total = 0, taken = 0;
        for (int a : arr) {
            if (a > t) {
                long long s = t + 1 + a, d = a - t;
                total += (s % 2 == 0) ? (s / 2) * d : s * (d / 2);
                taken += d;
            }
        }
        return total + (m - taken) * t;
    }
};
