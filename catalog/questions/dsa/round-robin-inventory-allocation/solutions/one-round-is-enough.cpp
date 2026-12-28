#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> unservedCustomers(vector<int>& customer_ids, vector<int>& quantities, vector<int>& bids, vector<int>& times, int inventory) {
        // Highest bid first; equal bids go by the earlier time.
        vector<int> order(customer_ids.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (bids[a] != bids[b]) return bids[a] > bids[b];
            return times[a] < times[b];
        });
        int left = inventory;
        vector<int> unserved;
        // Nobody gives a unit back, so whoever gets one in the first round is served for good.
        for (int i : order) {
            if (quantities[i] > 0 && left > 0) left--;
            else unserved.push_back(customer_ids[i]);
        }
        sort(unserved.begin(), unserved.end());
        return unserved;
    }
};
