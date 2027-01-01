#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    unordered_map<int, int> distancesInside(int start, int mask, vector<vector<int>>& edges) {
        // Walk outward from start along roads whose both ends are in the group.
        unordered_map<int, int> dist;
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int x = q.front();
            q.pop();
            for (auto& e : edges) {
                if (e[0] != x && e[1] != x) continue;
                int y = e[0] == x ? e[1] : e[0];
                if (((mask >> (y - 1)) & 1) && !dist.count(y)) {
                    int next = dist[x] + 1;
                    dist[y] = next;
                    q.push(y);
                }
            }
        }
        return dist;
    }

public:
    vector<int> countConnectedGroups(int n, vector<vector<int>>& edges) {
        vector<int> answer(n - 1, 0);
        for (int mask = 1; mask < (1 << n); mask++) {
            // Bit city - 1 of mask is set when the city is in the group.
            vector<int> group;
            for (int city = 1; city <= n; city++) {
                if ((mask >> (city - 1)) & 1) group.push_back(city);
            }
            int size = group.size();
            if (size < 2) continue;
            int spread = 0;
            int reached = 0;
            for (int start : group) {
                unordered_map<int, int> dist = distancesInside(start, mask, edges);
                reached = dist.size();
                if (reached < size) break;
                for (auto& entry : dist) spread = max(spread, entry.second);
            }
            // A walk that misses a city means the group is not connected.
            if (reached == size) answer[spread - 1]++;
        }
        return answer;
    }
};
