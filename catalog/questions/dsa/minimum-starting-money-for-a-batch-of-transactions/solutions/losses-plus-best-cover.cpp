#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long startingMoney(vector<vector<int>>& transactions) {
        long long totalLoss = 0;
        int bestCover = 0;
        for (const vector<int>& t : transactions) {
            int cost = t[0], cashback = t[1];
            int loss = max(0, cost - cashback);  // gone for good
            int cover = min(cost, cashback);  // needed on hand, then paid back
            totalLoss += loss;
            bestCover = max(bestCover, cover);
        }
        return totalLoss + bestCover;
    }
};
