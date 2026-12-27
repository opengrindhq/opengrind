#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> allocateUnfilled(vector<int>& bids, vector<int>& requests, int stock) {
        int n = bids.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return bids[a] > bids[b]; });
        vector<int> unfilled;
        int start = 0;
        while (start < n) {
            int end = start;
            while (end < n && bids[order[end]] == bids[order[start]]) end++;
            vector<int> group(order.begin() + start, order.begin() + end);
            sort(group.begin(), group.end());
            long long demand = 0;
            int maxReq = 0;
            for (int i : group) {
                demand += requests[i];
                maxReq = max(maxReq, requests[i]);
            }
            if (stock >= demand) {
                stock -= (int)demand;
            } else {
                auto unitsFor = [&](int rounds) {
                    long long s = 0;
                    for (int i : group) s += min(requests[i], rounds);
                    return s;
                };
                // Find the most full rounds the stock can pay for.
                int lo = 0, hi = maxReq;
                while (lo < hi) {
                    int mid = (lo + hi + 1) / 2;
                    long long needed = unitsFor(mid);
                    if (needed <= stock) lo = mid; else hi = mid - 1;
                }
                int rounds = lo;
                // The next round can't finish: its units go to the first customers still waiting.
                long long extra = stock - unitsFor(rounds);
                for (int i : group) {
                    int got = min(requests[i], rounds);
                    if (requests[i] > rounds && extra > 0) {
                        got++;
                        extra--;
                    }
                    if (got < requests[i]) unfilled.push_back(i);
                }
                stock = 0;
            }
            start = end;
        }
        sort(unfilled.begin(), unfilled.end());
        return unfilled;
    }
};
