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
            int waiting = values[small];
            int partner = values[big];
            long long need = 2LL * waiting;
            if (small < half && need <= partner) {
                small++;
            }
        }
        return 2 * small;
    }
};
