#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumStrongPairXor(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            int x = ordered[i];
            int limit = 2 * x;
            for (int j = i + 1; j < n; j++) {
                int y = ordered[j];
                if (y > limit) {
                    break;
                }
                int value = x ^ y;
                best = max(best, value);
            }
        }
        return best;
    }
};
