#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintTime(int painters, vector<int>& boards, int unitTime) {
        auto paintersNeeded = [&](long long cap) {
            int count = 1;
            long long load = 0;
            for (int board : boards) {
                if (load + board > cap) {
                    count++;
                    load = board;
                } else {
                    load += board;
                }
            }
            return count;
        };
        long long total = accumulate(boards.begin(), boards.end(), 0LL);
        long long lo = *max_element(boards.begin(), boards.end());
        long long hi = total;
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            int needed = paintersNeeded(mid);
            if (needed <= painters) {
                hi = mid;  // mid works, so every larger cap does too; mid may still be the smallest
            } else {
                lo = mid + 1;  // mid needs too many painters, so every smaller cap does too
            }
        }
        return (int)(lo * unitTime % 10000003LL);
    }
};
