#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTotalReward(vector<int>& rewardValues) {
        vector<int> values = rewardValues;
        sort(values.begin(), values.end());
        int top = 2 * values.back();
        vector<bool> reachable(top + 1, false);
        reachable[0] = true;
        for (int value : values) {
            // A total can take this value only when it is below the value.
            for (int total = value - 1; total >= 0; total--) {
                if (reachable[total]) {
                    reachable[total + value] = true;
                }
            }
        }
        for (int total = top; total > 0; total--) {
            if (reachable[total]) {
                return total;
            }
        }
        return 0;
    }
};
