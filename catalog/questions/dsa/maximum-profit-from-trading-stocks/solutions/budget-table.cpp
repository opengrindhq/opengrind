#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& present, vector<int>& future, int budget) {
        vector<int> best(budget + 1, 0);
        for (size_t i = 0; i < present.size(); i++) {
            int profit = future[i] - present[i];
            if (profit <= 0) continue;
            for (int money = budget; money >= present[i]; money--)
                best[money] = max(best[money], best[money - present[i]] + profit);
        }
        return best[budget];
    }
};
