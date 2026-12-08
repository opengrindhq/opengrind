#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCoins(vector<int>& prices) {
        int n = prices.size();
        vector<int> cost(n + 2, 0);
        deque<int> window;
        window.push_back(n + 1);
        for (int f = n; f >= 1; f--) {
            if (f < n) {
                while (!window.empty() && cost[window.back()] >= cost[f + 1]) {
                    window.pop_back();
                }
                window.push_back(f + 1);
            }
            while (window.front() > 2 * f + 1) {
                window.pop_front();
            }
            cost[f] = prices[f - 1] + cost[window.front()];
        }
        return cost[1];
    }
};
