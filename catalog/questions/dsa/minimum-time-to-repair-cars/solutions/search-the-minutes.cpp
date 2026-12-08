#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    long long repairCars(vector<int>& ranks, int cars) {
        // Count mechanics by rank: there are at most 100 ranks, however many mechanics there are.
        vector<long long> count(101, 0);
        long long fastest = 100;
        for (int r : ranks) {
            count[r]++;
            fastest = min(fastest, (long long)r);
        }
        long long low = 0, high = fastest * cars * cars;  // the fastest mechanic doing every car alone always works
        while (low < high) {
            long long mid = low + (high - low) / 2;
            long long done = 0;
            for (int r = 1; r <= 100; r++) {
                if (count[r] > 0) done += count[r] * isqrtll(mid / r);
            }
            if (done >= cars) high = mid;
            else low = mid + 1;
        }
        return low;
    }

private:
    static long long isqrtll(long long x) {
        long long s = (long long)sqrtl((long double)x);
        while (s * s > x) s--;
        while ((s + 1) * (s + 1) <= x) s++;
        return s;
    }
};
