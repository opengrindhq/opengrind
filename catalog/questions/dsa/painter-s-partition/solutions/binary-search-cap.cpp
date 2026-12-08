#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintTime(int painters, vector<int>& boards, int unitTime) {
        auto needed = [&](long long cap) {
            long long count = 1, load = 0;
            for (long long c : boards) {
                if (load + c > cap) {
                    count++;
                    load = c;
                } else {
                    load += c;
                }
            }
            return count;
        };
        long long lo = *max_element(boards.begin(), boards.end());
        long long hi = accumulate(boards.begin(), boards.end(), 0LL);
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            if (needed(mid) <= painters) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int)((lo * (long long)unitTime) % 10000003LL);
    }
};
