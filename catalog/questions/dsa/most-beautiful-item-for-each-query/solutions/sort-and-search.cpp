#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumBeauty(vector<vector<int>>& items, vector<int>& queries) {
        sort(items.begin(), items.end());
        int n = items.size();
        vector<int> prices(n), bestSoFar(n);
        int top = 0;
        for (int i = 0; i < n; i++) {
            prices[i] = items[i][0];
            top = max(top, items[i][1]);
            bestSoFar[i] = top;
        }
        vector<int> answer;
        answer.reserve(queries.size());
        for (int budget : queries) {
            int count = upper_bound(prices.begin(), prices.end(), budget) - prices.begin();
            answer.push_back(count ? bestSoFar[count - 1] : 0);
        }
        return answer;
    }
};
