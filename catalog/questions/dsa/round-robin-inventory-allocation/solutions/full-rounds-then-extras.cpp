#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> unservedCustomers(vector<int>& customer_ids, vector<int>& quantities, vector<int>& bids, vector<int>& times, int inventory) {
        int n = customer_ids.size();
        auto unitsNeeded = [&](long long k) {
            long long sum = 0;
            for (int q : quantities) sum += min<long long>(q, k);
            return sum;
        };
        long long lo = 0, hi = *max_element(quantities.begin(), quantities.end());
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;
            long long needed = unitsNeeded(mid);
            if (needed <= inventory) lo = mid;
            else hi = mid - 1;
        }
        vector<long long> got(n);
        for (int i = 0; i < n; i++) got[i] = min<long long>(quantities[i], lo);
        long long left = inventory - unitsNeeded(lo);
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (bids[a] != bids[b]) return bids[a] > bids[b];
            return times[a] < times[b];
        });
        for (int i : order) {
            if (left == 0) break;
            if (quantities[i] > lo) { got[i]++; left--; }
        }
        vector<int> result;
        for (int i = 0; i < n; i++) if (got[i] == 0) result.push_back(customer_ids[i]);
        sort(result.begin(), result.end());
        return result;
    }
};
