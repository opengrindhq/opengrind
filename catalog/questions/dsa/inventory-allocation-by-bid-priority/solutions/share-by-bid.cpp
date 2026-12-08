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
        int pos = 0;
        while (pos < n) {
            int end = pos;
            while (end < n && bids[order[end]] == bids[order[pos]]) end++;
            vector<int> group(order.begin() + pos, order.begin() + end);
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
                auto total = [&](int t) {
                    long long s = 0;
                    for (int i : group) s += min(requests[i], t);
                    return s;
                };
                int lo = 0, hi = maxReq;
                while (lo < hi) {
                    int mid = (lo + hi + 1) / 2;
                    if (total(mid) <= stock) lo = mid; else hi = mid - 1;
                }
                long long extra = stock - total(lo);
                for (int i : group) {
                    int got = min(requests[i], lo);
                    if (requests[i] > lo && extra > 0) {
                        got++;
                        extra--;
                    }
                    if (got < requests[i]) unfilled.push_back(i);
                }
                stock = 0;
            }
            pos = end;
        }
        sort(unfilled.begin(), unfilled.end());
        return unfilled;
    }
};
