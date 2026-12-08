#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long totalCost(vector<int>& costs, int k, int candidates) {
        int n = costs.size();
        // (cost, position) for the candidates at each end: the smallest pair is the cheapest, earliest worker.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> left, right;
        int lo = 0, hi = n - 1;
        while ((int)left.size() < candidates && lo <= hi) {
            left.push({costs[lo], lo});
            lo++;
        }
        while ((int)right.size() < candidates && lo <= hi) {
            right.push({costs[hi], hi});
            hi--;
        }
        long long total = 0;
        for (int s = 0; s < k; s++) {
            bool fromRight = !right.empty() && (left.empty() || right.top() < left.top());
            if (fromRight) {
                total += right.top().first;
                right.pop();
                if (lo <= hi) {
                    right.push({costs[hi], hi});
                    hi--;
                }
            } else {
                total += left.top().first;
                left.pop();
                if (lo <= hi) {
                    left.push({costs[lo], lo});
                    lo++;
                }
            }
        }
        return total;
    }
};
