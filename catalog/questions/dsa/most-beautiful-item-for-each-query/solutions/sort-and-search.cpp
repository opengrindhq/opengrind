#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumBeauty(vector<vector<int>>& items, vector<int>& queries) {
        sort(items.begin(), items.end());
        int n = items.size();
        // bestSoFar[i] is the highest beauty among items 0 to i, in price order.
        vector<int> bestSoFar;
        int top = 0;
        for (int i = 0; i < n; i++) {
            int beauty = items[i][1];
            top = max(top, beauty);
            bestSoFar.push_back(top);
        }
        vector<int> answer;
        for (int budget : queries) {
            // Find how many items the budget can buy. The count is always between lo and hi.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                int price = items[mid][0];
                if (price <= budget) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            answer.push_back(lo > 0 ? bestSoFar[lo - 1] : 0);
        }
        return answer;
    }
};
