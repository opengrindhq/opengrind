#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countOrders(int n) {
        const long long MOD = 1000000007LL;
        vector<vector<string>> lists(1);
        for (int i = 1; i <= n; i++) {
            int events = 2 * i;
            vector<vector<string>> longer;
            for (const vector<string>& old : lists) {
                for (int pickup = 0; pickup < events - 1; pickup++) {
                    for (int delivery = pickup + 1; delivery < events; delivery++) {
                        // The pair takes these two places; the old events fill the rest in their old order.
                        vector<string> made = old;
                        made.insert(made.begin() + pickup, "P" + to_string(i));
                        made.insert(made.begin() + delivery, "D" + to_string(i));
                        longer.push_back(move(made));
                    }
                }
            }
            lists = move(longer);
        }
        return (int)((long long)lists.size() % MOD);
    }
};
