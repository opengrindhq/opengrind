#include <vector>
using namespace std;

class Solution {
public:
    int buyChoco(vector<int>& prices, int money) {
        int n = prices.size();
        int best = -1;  // -1: no pair fits yet
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int cost = prices[i] + prices[j];
                if (cost <= money && (best == -1 || cost < best)) {
                    best = cost;
                }
            }
        }
        return best != -1 ? money - best : money;
    }
};
