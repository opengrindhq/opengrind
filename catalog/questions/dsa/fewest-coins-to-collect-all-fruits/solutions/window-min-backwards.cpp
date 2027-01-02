#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCoins(vector<int>& prices) {
        int n = prices.size();
        // cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
        vector<int> cost(n + 2, 0);
        // Candidates for the next purchase, oldest (largest number) at the front. Costs rise towards the back.
        deque<int> window;
        window.push_back(n + 1);
        for (int f = n; f >= 1; f--) {
            int price = prices[f - 1];
            int reach = min(2 * f + 1, n + 1);  // the next purchase comes no later than this; n + 1 means there is none
            if (f < n) {
                int newer = f + 1;
                while (!window.empty() && cost[window.back()] >= cost[newer]) {
                    window.pop_back();  // no cheaper than newer, and it goes out of reach sooner
                }
                window.push_back(newer);
            }
            while (window.front() > reach) {
                window.pop_front();  // out of reach for f, and for every smaller fruit too
            }
            int pick = window.front();
            int total = price + cost[pick];
            cost[f] = total;
        }
        return cost[1];
    }
};
