#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countPairsByDistance(int n, int x, int y) {
        int a = min(x, y), b = max(x, y);
        vector<long long> answer(n, 0);
        if (a == b) {
            for (int k = 1; k <= n; k++) answer[k - 1] = 2LL * (n - k);
            return answer;
        }
        int ring = b - a + 1, left = a - 1, right = n - b;
        int half = ring / 2;
        vector<long long> pairs(n + 4, 0);
        vector<long long> around(half + 1, 0);

        // Two ring houses. Going once round meets each pair from both of its ends.
        for (int gap = 1; gap <= half; gap++) {
            around[gap] = 2 * gap < ring ? 2 : 1;
            long long found = ring * around[gap] / 2;
            pairs[gap] += found;
        }

        for (int size : {left, right}) {
            // The tail's houses with the ring end it hangs from, then with each other.
            for (int d = 1; d <= size; d++) pairs[d] += 1;
            for (int d = 1; d < size; d++) pairs[d] += size - d;
            // The tail's houses with the ring houses t streets round from that end.
            vector<long long> changes(n + 4, 0);
            vector<long long> added(n + 4, 0);
            for (int t = 1; t <= half; t++) {
                int first = t + 1, last = t + size;
                changes[first] += around[t];
                changes[last + 1] -= around[t];
            }
            for (int k = 1; k <= n; k++) {
                added[k] = added[k - 1] + changes[k];
                pairs[k] += added[k];
            }
        }

        // One house in each tail, with the extra street between them.
        vector<long long> jumps(n + 4, 0);
        for (int back = 1; back <= left; back++) {
            int near = back + 1 + 1, far = back + 1 + right;
            jumps[near] += 1;
            jumps[far + 1] -= 1;
        }
        vector<long long> crossing(n + 4, 0);
        for (int k = 1; k <= n; k++) {
            crossing[k] = crossing[k - 1] + jumps[k];
            pairs[k] += crossing[k];
        }

        for (int k = 1; k <= n; k++) answer[k - 1] = 2 * pairs[k];
        return answer;
    }
};
