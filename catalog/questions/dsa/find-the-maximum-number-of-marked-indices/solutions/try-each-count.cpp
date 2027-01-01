#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNumOfMarkedIndices(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        int best = 0;
        for (int pairs = 1; pairs <= n / 2; pairs++) {
            vector<int> smalls(values.begin(), values.begin() + pairs);
            int start = n - pairs;
            vector<int> partners(values.begin() + start, values.end());
            int fitting = 0;
            while (fitting < pairs && 2LL * smalls[fitting] <= partners[fitting]) {
                fitting++;
            }
            if (fitting < pairs) break;
            best = pairs;
        }
        return 2 * best;
    }
};
