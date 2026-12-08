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
        int best = (carried + 1) * (carried + 1) + solve(left + 1, right, 0);
        for (int mid = left + 1; mid <= right; mid++) {
            if (b[mid] == b[left]) {
                best = max(best, solve(left + 1, mid - 1, 0) + solve(mid, right, carried + 1));
            }
        }
        memo[left][right][carried] = best;
        return best;
    }
};
