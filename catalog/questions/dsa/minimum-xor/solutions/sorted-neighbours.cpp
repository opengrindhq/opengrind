#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minXor(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int best = INT_MAX;
        for (size_t i = 0; i + 1 < ordered.size(); i++) {
            best = min(best, ordered[i] ^ ordered[i + 1]);
        }
        return best;
    }
};
