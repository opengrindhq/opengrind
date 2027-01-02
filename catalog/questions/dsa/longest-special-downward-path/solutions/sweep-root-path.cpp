#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestSpecialPath(vector<vector<int>>& edges, vector<int>& nums) {
        int n = nums.size();
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        int maxValue = *max_element(nums.begin(), nums.end());
        vector<vector<int>> copies(maxValue + 1);  // value -> depths of its copies on the current path, in order
        vector<int> parent(n, -1), savedTriple(n, -1);
        vector<long long> dist(n, 0);
        vector<int> path;  // the nodes from the root down to the current node, one at each depth
        set<int> pairLimits;  // for each value on the path at least twice, the depth of its second-latest copy
        int tripleLimit = -1;
        long long bestLen = -1;
        int bestNodes = 0;
        vector<int> stack = {0};  // a node v to enter, or v + n to leave it
        while (!stack.empty()) {
            int item = stack.back();
            stack.pop_back();
            if (item >= n) {
                int v = item - n;
                path.pop_back();
                vector<int>& lst = copies[nums[v]];
                lst.pop_back();
                int k = lst.size();
                if (k >= 1) pairLimits.erase(lst[k - 1]);
                if (k >= 2) pairLimits.insert(lst[k - 2]);
                tripleLimit = savedTriple[v];
                continue;
            }
            int v = item;
            int d = path.size();  // v's depth
            path.push_back(v);
            vector<int>& lst = copies[nums[v]];
            int k = lst.size();
            savedTriple[v] = tripleLimit;
            if (k >= 2) {
                pairLimits.erase(lst[k - 2]);
                tripleLimit = max(tripleLimit, lst[k - 2]);
            }
            if (k >= 1) pairLimits.insert(lst[k - 1]);
            lst.push_back(d);
            int secondPair = -1;
            if (pairLimits.size() >= 2) secondPair = *next(pairLimits.rbegin());
            int low = max(tripleLimit, secondPair) + 1;
            int top = path[low];  // the highest node a special path down to v can start from
            long long length = dist[v] - dist[top];
            int nodes = d - low + 1;
            if (length > bestLen || (length == bestLen && nodes < bestNodes)) {
                bestLen = length;
                bestNodes = nodes;
            }
            stack.push_back(v + n);
            for (auto& edge : adj[v]) {
                int u = edge.first;
                if (u != parent[v]) {
                    parent[u] = v;
                    dist[u] = dist[v] + edge.second;
                    stack.push_back(u);
                }
            }
        }
        return {(int)bestLen, bestNodes};
    }
};
