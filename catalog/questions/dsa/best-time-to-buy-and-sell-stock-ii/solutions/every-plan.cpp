#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int total = best(prices, 0, false);
        return total;
    }

private:
    // The most money the days from `day` on can add, given whether we hold a share.
    int best(const vector<int>& prices, int day, bool holding) {
        if (day == (int)prices.size()) return 0;  // an unsold share is worth nothing now
        int price = prices[day];
        string move = "wait";
        int waited = best(prices, day + 1, holding);
        int after, moved;
        if (holding) {
            move = "sell";
            after = best(prices, day + 1, false);
            moved = after + price;
        } else {
            move = "buy";
            after = best(prices, day + 1, true);
            moved = after - price;
        }
        int answer = max(waited, moved);
        return answer;
    }
};
