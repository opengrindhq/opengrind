#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPairSum(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size(), best = 0;
        for (int i = 0; i < n / 2; i++) best = max(best, ordered[i] + ordered[n - 1 - i]);
        return best;
    }
};
