#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxTargetNodes(vector<vector<int>>& edges1, vector<vector<int>>& edges2) {
        vector<int> colour1 = colourTree(edges1);
        vector<int> colour2 = colourTree(edges2);
        int sizes1[2] = {0, 0}, sizes2[2] = {0, 0};
        for (int c : colour1) sizes1[c]++;
        for (int c : colour2) sizes2[c]++;
        // Joining i to a node of the other tree counts that node's odd-distance class, so the larger class wins.
        int bestPartner = max(sizes2[0], sizes2[1]);
        vector<int> answer(colour1.size());
        for (size_t i = 0; i < colour1.size(); i++) answer[i] = sizes1[colour1[i]] + bestPartner;
        return answer;
    }

private:
    // Colours each node 0 or 1 so that every edge joins two different colours. Node 0 gets colour 0.
    static vector<int> colourTree(const vector<vector<int>>& edges) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (const auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> colour(n, -1);
        colour[0] = 0;
        vector<int> queue = {0};
        for (size_t head = 0; head < queue.size(); head++) {
            int v = queue[head];
            for (int u : adj[v]) {
                if (colour[u] < 0) {
                    colour[u] = 1 - colour[v];
                    queue.push_back(u);
                }
            }
        }
        return colour;
    }
};
