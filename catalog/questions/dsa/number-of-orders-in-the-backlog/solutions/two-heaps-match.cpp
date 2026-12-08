#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getNumberOfBacklogOrders(vector<vector<int>>& orders) {
        const long long MOD = 1000000007LL;
        vector<long long> amount;
        // Max-heap of buys and min-heap of sells, each entry (price, batch index).
        priority_queue<pair<int, int>> buy;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> sell;
        for (auto& o : orders) {
            int price = o[0];
            long long count = o[1];
            if (o[2] == 0) {
                while (count > 0 && !sell.empty() && sell.top().first <= price) {
                    int i = sell.top().second;
                    long long take = min(count, amount[i]);
                    count -= take;
                    amount[i] -= take;
                    if (amount[i] == 0) sell.pop();
                }
                if (count > 0) {
                    amount.push_back(count);
                    buy.push({price, (int)amount.size() - 1});
                }
            } else {
                while (count > 0 && !buy.empty() && buy.top().first >= price) {
                    int i = buy.top().second;
                    long long take = min(count, amount[i]);
                    count -= take;
                    amount[i] -= take;
                    if (amount[i] == 0) buy.pop();
                }
                if (count > 0) {
                    amount.push_back(count);
                    sell.push({price, (int)amount.size() - 1});
                }
            }
        }
        long long total = 0;
        for (long long a : amount) total += a;
        return (int)(total % MOD);
    }
};
