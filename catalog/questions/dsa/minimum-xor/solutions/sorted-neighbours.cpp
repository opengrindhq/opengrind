#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minXor(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            int low = ordered[i];
            int high = ordered[i + 1];
            int value = low ^ high;
            if (value < best) {
                best = value;
            }
        }
        return best;
    }
};
