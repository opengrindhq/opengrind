#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int largestStrongPairXor(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        const int BITS = 20;
        // A binary trie of the window's values. Node 0 is the root and a link of 0 means no child.
        vector<array<int, 2>> child(1, array<int, 2>{0, 0});
        vector<int> count(1, 0);

        auto change = [&](int value, int delta) {
            int node = 0;
            for (int b = BITS - 1; b >= 0; b--) {
                int bit = (value >> b) & 1;
                if (child[node][bit] == 0) {
                    child.push_back(array<int, 2>{0, 0});
                    count.push_back(0);
                    child[node][bit] = (int)child.size() - 1;
                }
                node = child[node][bit];
                count[node] += delta;
            }
        };

        auto largestXorWith = [&](int value) {
            int node = 0, result = 0;
            for (int b = BITS - 1; b >= 0; b--) {
                int bit = (value >> b) & 1;
                int want = child[node][1 - bit];
                if (want != 0 && count[want] > 0) {
                    result |= 1 << b;
                    node = want;
                } else {
                    node = child[node][bit];
                }
            }
            return result;
        };

        int best = 0, left = 0;
        for (int right = 0; right < (int)values.size(); right++) {
            int y = values[right];
            change(y, 1);
            // A value x can pair with y only when 2 * x >= y.
            while (2LL * values[left] < y) {
                change(values[left], -1);
                left++;
            }
            best = max(best, largestXorWith(y));
        }
        return best;
    }
};
