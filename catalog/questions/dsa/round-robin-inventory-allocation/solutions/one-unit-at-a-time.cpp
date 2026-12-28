#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> unservedCustomers(vector<int>& customer_ids, vector<int>& quantities, vector<int>& bids, vector<int>& times, int inventory) {
        int n = customer_ids.size();
        // Highest bid first; equal bids go by the earlier time.
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (bids[a] != bids[b]) return bids[a] > bids[b];
            return times[a] < times[b];
        });
        vector<int> got(n, 0);
        int left = inventory;
        bool gave = true;
        // Keep going round until the stock is gone or nobody wants more.
        while (left > 0 && gave) {
            gave = false;
            for (int i : order) {
                if (left == 0) break;
                if (got[i] < quantities[i]) {
                    got[i]++;
                    left--;
                    gave = true;
                }
            }
        }
        vector<int> unserved;
        for (int c = 0; c < n; c++) if (got[c] == 0) unserved.push_back(customer_ids[c]);
        sort(unserved.begin(), unserved.end());
        return unserved;
    }
};
