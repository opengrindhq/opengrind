#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findCrossingTime(int n, int k, vector<vector<int>>& time) {
        // Sorting by left + right keeps ties in index order, so the largest index is the least efficient worker.
        vector<vector<int>> workers = time;
        stable_sort(workers.begin(), workers.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[0] + a[2] < b[0] + b[2];
        });
        priority_queue<int> waitingLeft;
        for (int w = 0; w < k; w++) waitingLeft.push(w);
        priority_queue<int> waitingRight;
        using Event = pair<long long, int>;
        priority_queue<Event, vector<Event>, greater<Event>> picking, putting;
        long long t = 0;
        int toPick = n, arrived = 0;
        while (true) {
            while (!putting.empty() && putting.top().first <= t) {
                waitingLeft.push(putting.top().second);
                putting.pop();
            }
            while (!picking.empty() && picking.top().first <= t) {
                waitingRight.push(picking.top().second);
                picking.pop();
            }
            if (!waitingRight.empty()) {
                int w = waitingRight.top();
                waitingRight.pop();
                t += workers[w][2];
                if (++arrived == n) return (int)t;
                putting.push({t + workers[w][3], w});
            } else if (!waitingLeft.empty() && toPick > 0) {
                int w = waitingLeft.top();
                waitingLeft.pop();
                t += workers[w][0];
                toPick--;
                picking.push({t + workers[w][1], w});
            } else {
                // The bridge stays free until the next worker finishes a step.
                long long next = -1;
                if (!picking.empty()) next = picking.top().first;
                if (!putting.empty() && (next < 0 || putting.top().first < next)) next = putting.top().first;
                t = next;
            }
        }
    }
};
