#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumInvitations(vector<int>& favorite) {
        int n = favorite.size();
        vector<int> indeg(n, 0), depth(n, 0);
        for (int f : favorite) indeg[f]++;

        vector<int> queue;
        for (int i = 0; i < n; i++)
            if (indeg[i] == 0) queue.push_back(i);
        for (size_t head = 0; head < queue.size(); head++) {
            int u = queue[head];
            int v = favorite[u];
            depth[v] = max(depth[v], depth[u] + 1);
            if (--indeg[v] == 0) queue.push_back(v);
        }

        vector<bool> visited(n, false);
        int bestRing = 0, pairTotal = 0;
        for (int i = 0; i < n; i++) {
            if (indeg[i] == 0 || visited[i]) continue;
            vector<int> ring;
            int j = i;
            while (!visited[j]) {
                visited[j] = true;
                ring.push_back(j);
                j = favorite[j];
            }
            if (ring.size() == 2) pairTotal += 2 + depth[ring[0]] + depth[ring[1]];
            else bestRing = max(bestRing, (int)ring.size());
        }
        return max(bestRing, pairTotal);
    }
};
