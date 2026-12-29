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
        vector<vector<int>> levels;  // levels[j][i] is the GCD of the 2^j entries from index i
        levels.push_back(nums);
        while ((1 << levels.size()) <= n) {
            int k = levels.size();
            int span = 1 << k;  // length of the new blocks
            int half = 1 << (k - 1);
            int size = n - span + 1;
            vector<int> cur(size);
            for (int i = 0; i < size; i++) {
                int first = levels[k - 1][i];
                int second = levels[k - 1][i + half];
                cur[i] = gcdInt(first, second);
            }
            levels.push_back(cur);
        }
        auto good = [&](int start, int length) {
            int j = 0;
            while ((1 << (j + 1)) <= length) j++;
            int size = 1 << j;  // the longest stored block that fits
            int front = levels[j][start];
            int tail = start + length - size;  // the last block ends where the window ends
            int back = levels[j][tail];
            int shared = gcdInt(front, back);
            return shared >= 2;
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
            int needed = changesNeeded(mid);
            if (needed <= maxC) hi = mid;  // every bigger limit fits too; mid may still be the smallest
            else lo = mid + 1;  // every smaller limit needs at least as many changes
        }
        return lo;
    }
};
