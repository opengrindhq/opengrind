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
        int lo = 0, hi = n - 1;  // workers from lo to hi are not yet in either group
        while ((int)left.size() < candidates && lo <= hi) {
            left.push({costs[lo], lo});
            lo++;
        }
        while ((int)right.size() < candidates && lo <= hi) {
            right.push({costs[hi], hi});
            hi--;
        }
        long long total = 0;
        for (int session = 0; session < k; session++) {
            bool fromRight = !right.empty() && (left.empty() || right.top() < left.top());
            int cost;
            // Refill only the end that was used, from the workers not yet in a group.
            if (fromRight) {
                cost = right.top().first;
                right.pop();
                if (lo <= hi) {
                    right.push({costs[hi], hi});
                    hi--;
                }
            } else {
                cost = left.top().first;
                left.pop();
                if (lo <= hi) {
                    left.push({costs[lo], lo});
                    lo++;
                }
            }
            total += cost;
        }
        return total;
    }
};
