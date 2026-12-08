#include <algorithm>
#include <numeric>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    double mincostToHireWorkers(vector<int>& quality, vector<int>& wage, int k) {
        int n = quality.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        // Compare wage/quality exactly by cross-multiplying, so equal rates never look different.
        sort(order.begin(), order.end(), [&](int a, int b) {
            return (long long)wage[a] * quality[b] < (long long)wage[b] * quality[a];
        });
        priority_queue<int> group;  // max-heap of the qualities in the group
        long long total = 0;
        double best = 1e18;
        for (int i : order) {
            double rate = (double)wage[i] / quality[i];
            group.push(quality[i]);
            total += quality[i];
            if ((int)group.size() > k) {
                total -= group.top();
                group.pop();
            }
            if ((int)group.size() == k) best = min(best, rate * total);
        }
        return best;
    }
};
