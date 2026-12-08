#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxProfit(int length, vector<int>& price) {
        vector<long long> best(length + 1, 0);
        for (int size = 1; size <= length; size++) {
            for (int k = 1; k <= size; k++)
                best[size] = max(best[size], (long long)price[k - 1] + best[size - k]);
        }
        return (int)best[length];
    }
};
