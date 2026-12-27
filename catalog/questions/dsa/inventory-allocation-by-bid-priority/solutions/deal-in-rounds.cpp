#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> allocateUnfilled(vector<int>& bids, vector<int>& requests, int stock) {
        int n = bids.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        // Highest bid first. The sort is stable, so equal bids stay in index order.
        stable_sort(order.begin(), order.end(), [&](int a, int b) { return bids[a] > bids[b]; });
        vector<int> got(n, 0);
        int start = 0;
        while (start < n) {
            int bid = bids[order[start]];
            vector<int> waiting;  // the customers with this bid who still want a unit
            int end = start;
            while (end < n && bids[order[end]] == bid) {
                if (requests[order[end]] > 0) waiting.push_back(order[end]);
                end++;
            }
            int rounds = 0;
            while (!waiting.empty() && stock > 0) {
                rounds++;
                vector<int> still;
                for (int i : waiting) {
                    if (stock > 0) {
                        got[i]++;
                        stock--;
                    }
                    if (got[i] < requests[i]) still.push_back(i);
                }
                waiting = still;
            }
            start = end;
        }
        vector<int> unfilled;
        for (int i = 0; i < n; i++) {
            if (got[i] < requests[i]) unfilled.push_back(i);
        }
        return unfilled;
    }
};
