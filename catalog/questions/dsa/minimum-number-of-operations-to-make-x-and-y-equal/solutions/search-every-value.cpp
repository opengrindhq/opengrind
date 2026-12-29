#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperationsToMakeEqual(int x, int y) {
        // A multiple of 11 or 5 is never more than 10 steps up, so no best route climbs past this.
        int limit = max(x, y) + 10;
        unordered_map<int, int> dist;
        dist[x] = 0;
        std::queue<int> queue;
        queue.push(x);
        while (!queue.empty()) {
            int value = queue.front();
            queue.pop();
            int ops = dist[value];
            if (value == y) return ops;
            vector<int> reached = {value + 1, value - 1};
            if (value % 11 == 0) reached.push_back(value / 11);
            if (value % 5 == 0) reached.push_back(value / 5);
            for (int nxt : reached) {
                if (nxt >= 1 && nxt <= limit && !dist.count(nxt)) {
                    dist[nxt] = ops + 1;
                    queue.push(nxt);
                }
            }
        }
        return -1;
    }
};
