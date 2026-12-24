#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int removeBoxes(vector<int>& boxes) {
        b = boxes;
        int n = (int)b.size();
        memo.assign(n, vector<vector<int>>(n, vector<int>(n + 1, -1)));
        return solve(0, n - 1, 0);
    }

private:
    vector<int> b;
    vector<vector<vector<int>>> memo;

    int solve(int left, int right, int carried) {
        if (left > right) return 0;
        while (left < right && b[left + 1] == b[left]) {
            left++;
            carried++;
        }
        int& cached = memo[left][right][carried];
        if (cached >= 0) return cached;
        // The front block goes now.
        int block = carried + 1;
        int score = block * block;
        int rest = solve(left + 1, right, 0);
        int alone = score + rest;
        int best = alone;
        // Or it waits for a later box of its colour, and everything between is cleared first.
        for (int mid = left + 1; mid <= right; mid++) {
            if (b[mid] == b[left]) {
                int between = solve(left + 1, mid - 1, 0);
                int joined = solve(mid, right, block);
                int together = between + joined;
                best = max(best, together);
            }
        }
        memo[left][right][carried] = best;
        return best;
    }
};
