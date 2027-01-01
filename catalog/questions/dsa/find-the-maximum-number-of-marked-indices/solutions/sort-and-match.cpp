#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNumOfMarkedIndices(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int half = values.size() / 2;
        int small = 0;
        for (int big = half; big < (int)values.size(); big++) {
            long long need = 2LL * values[small];
            if (small < half && need <= values[big]) {
                small++;
            }
        }
        return 2 * small;
    }
};
