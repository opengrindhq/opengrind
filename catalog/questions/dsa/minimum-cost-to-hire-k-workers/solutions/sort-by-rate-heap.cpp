#include <algorithm>
#include <numeric>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    double mincostToHireWorkers(vector<int>& quality, vector<int>& wage, int k) {
        int n = quality.size();
        vector<double> rates(n);  // the least each worker takes per unit of quality
        for (int i = 0; i < n; i++) rates[i] = (double)wage[i] / quality[i];
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return rates[a] < rates[b]; });
        priority_queue<int> heap;  // a max-heap: the top is the largest quality in the group
        long long total = 0;
        double best = 1e18;
        for (int i : order) {
            double rate = rates[i];  // the highest rate so far, so everyone in the heap accepts it
            heap.push(quality[i]);
            total += quality[i];
            if ((int)heap.size() > k) {
                int dropped = heap.top();
                heap.pop();
                total -= dropped;
            }
            if ((int)heap.size() == k) {
                double cost = rate * total;
                best = min(best, cost);
            }
        }
        return best;
    }
};
