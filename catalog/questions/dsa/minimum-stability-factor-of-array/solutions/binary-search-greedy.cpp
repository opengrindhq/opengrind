#include <vector>
using namespace std;

static int gcdInt(int a, int b) {
    while (b != 0) {
        int t = a % b;
        a = b;
        b = t;
    }
    return a;
}

class Solution {
public:
    int minStabilityFactor(vector<int>& nums, int maxC) {
        int n = nums.size();
        vector<vector<int>> levels;
        levels.push_back(nums);
        while ((1 << levels.size()) <= n) {
            int k = levels.size();
            int half = 1 << (k - 1);
            int size = n - (1 << k) + 1;
            vector<int> cur(size);
            for (int i = 0; i < size; i++) {
                cur[i] = gcdInt(levels[k - 1][i], levels[k - 1][i + half]);
            }
            levels.push_back(cur);
        }
        auto good = [&](int start, int length) {
            int j = 0;
            while ((1 << (j + 1)) <= length) j++;
            return gcdInt(levels[j][start], levels[j][start + length - (1 << j)]) >= 2;
        };
        auto changesNeeded = [&](int longest) {
            int length = longest + 1;
            int count = 0;
            int last = -1;
            for (int s = 0; s + length <= n; s++) {
                if (last < s && good(s, length)) {
                    last = s + length - 1;
                    count++;
                }
            }
            return count;
        };
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (changesNeeded(mid) <= maxC) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
