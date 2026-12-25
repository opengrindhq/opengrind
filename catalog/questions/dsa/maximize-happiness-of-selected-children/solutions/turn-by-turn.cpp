#include <vector>
using namespace std;

class Solution {
public:
    long long maximumHappinessSum(vector<int>& happiness, int k) {
        vector<int> values = happiness;
        vector<int> available;
        for (int i = 0; i < (int)values.size(); i++) available.push_back(i);
        long long total = 0;
        for (int turn = 0; turn < k; turn++) {
            int at = 0;
            for (int j = 1; j < (int)available.size(); j++) {
                if (values[available[j]] > values[available[at]]) at = j;
            }
            int pick = available[at];
            total += values[pick];
            available.erase(available.begin() + at);
            for (int i : available) {
                if (values[i] > 0) values[i]--;
            }
        }
        return total;
    }
};
