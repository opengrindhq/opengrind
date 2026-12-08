#include <algorithm>
#include <functional>
#include <numeric>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& a, vector<int>& b, int k) {
        int n = a.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return b[x] < b[y]; });
        priority_queue<int, vector<int>, greater<int>> heap;
        long long total = 0, best = 0;
        for (int i : order) {
            if ((int)heap.size() == k - 1) best = max(best, (total + a[i]) * (long long)b[i]);
            heap.push(a[i]);
            total += a[i];
            if ((int)heap.size() > k - 1) {
                total -= heap.top();
                heap.pop();
            }
        }
        return best;
    }
};
