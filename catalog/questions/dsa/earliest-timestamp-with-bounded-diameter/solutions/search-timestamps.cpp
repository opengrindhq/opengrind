#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // The greatest distance between two users, or n if someone can't be reached.
    // Stops at the first distance over k.
    int greatestDistance(int n, const vector<vector<int>>& made, int k) {
        vector<vector<int>> adj(n);
        for (const auto& edge : made) {
            adj[edge[1]].push_back(edge[2]);
            adj[edge[2]].push_back(edge[1]);
        }
        int longest = 0;
        for (int s = 0; s < n; s++) {
            vector<int> dist(n, -1), ring = {s};
            dist[s] = 0;
            int far = 0;
            int missing = n - 1;
            while (true) {
                vector<int> next;
                for (int u : ring) {
                    for (int v : adj[u]) {
                        if (dist[v] < 0) {
                            dist[v] = far + 1;
                            next.push_back(v);
                        }
                    }
                }
                if (next.empty()) break;
                far++;
                missing -= next.size();
                ring = next;
            }
            if (missing > 0) return n;
            if (far > k) return far;
            longest = max(longest, far);
        }
        return longest;
    }

public:
    int earliestTime(int n, vector<vector<int>>& edges, int k) {
        sort(edges.begin(), edges.end());
        int longest = greatestDistance(n, edges, k);
        if (longest > k) return -1;
        int lo = 0, hi = (int)edges.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            vector<vector<int>> made(edges.begin(), edges.begin() + mid + 1);
            longest = greatestDistance(n, made, k);
            if (longest <= k) hi = mid;
            else lo = mid + 1;
        }
        return edges[lo][0];
    }
};
