#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestDivisibleSubset(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        // size[i] is how many values the largest set ending at values[i] holds.
        // prev[i] is the position of the value just before it in that set, or -1.
        vector<int> size(n, 1), prev(n, -1);
        int best = 0, bestSize = 0;
        for (int i = 0; i < n; i++) {
            // Only a smaller value can divide values[i]. Find the one whose set is largest.
            int before = -1, beforeSize = 0;
            for (int j = 0; j < i; j++) {
                if (values[i] % values[j] == 0) {
                    if (size[j] > beforeSize) {
                        before = j;
                        beforeSize = size[j];
                    }
                }
            }
            size[i] = beforeSize + 1;
            prev[i] = before;
            if (size[i] > bestSize) {
                best = i;
                bestSize = size[i];
            }
        }
        // Walk back from the end of the largest set.
        vector<int> chain;
        for (int at = best; at != -1; at = prev[at]) {
            chain.push_back(values[at]);
        }
        reverse(chain.begin(), chain.end());
        return chain;
    }
};
