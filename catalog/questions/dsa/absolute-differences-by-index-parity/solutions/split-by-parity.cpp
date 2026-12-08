#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> indexParityGaps(vector<int>& arr) {
        vector<int> totals(2, 0);
        bool seen[2] = {false, false};
        for (int i = 0; i < (int)arr.size(); i++) {
            int p = i % 2;
            if (!seen[p]) {
                totals[p] = arr[i];
                seen[p] = true;
            } else {
                totals[p] = abs(totals[p] - arr[i]);
            }
        }
        return totals;
    }
};
