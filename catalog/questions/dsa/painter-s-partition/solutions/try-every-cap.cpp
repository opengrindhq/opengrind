#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintTime(int painters, vector<int>& boards, int unitTime) {
        // The longest board goes to one painter, so no smaller cap can work. The sum of all the boards always does.
        long long cap = *max_element(boards.begin(), boards.end());
        while (true) {
            // Fill each painter in turn. A board opens a new painter only when it would push the open one over the cap.
            vector<vector<int>> runs(1);
            vector<long long> totals(1, 0);
            for (int board : boards) {
                long long before = totals.back();
                long long grown = before + board;
                if (grown > cap) {
                    runs.push_back({board});
                    totals.push_back(board);
                } else {
                    runs.back().push_back(board);
                    totals.back() = grown;
                }
            }
            int needed = (int)runs.size();
            if (needed <= painters) {
                return (int)(cap * unitTime % 10000003LL);
            }
            cap++;
        }
    }
};
