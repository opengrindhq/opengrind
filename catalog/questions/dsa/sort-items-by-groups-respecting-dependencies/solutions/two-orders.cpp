#include <numeric>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortItems(int n, int m, vector<int>& group, vector<vector<int>>& beforeItems) {
        // Each ungrouped item gets a group of its own, numbered after the real groups.
        vector<int> groupOf(n);
        int total = m;
        for (int i = 0; i < n; i++) {
            groupOf[i] = group[i] == -1 ? total++ : group[i];
        }
        vector<vector<int>> itemAdj(n), groupAdj(total);
        vector<int> itemNeed(n, 0), groupNeed(total, 0);
        for (int item = 0; item < n; item++) {
            for (int before : beforeItems[item]) {
                itemAdj[before].push_back(item);
                itemNeed[item]++;
                if (groupOf[before] != groupOf[item]) {
                    groupAdj[groupOf[before]].push_back(groupOf[item]);
                    groupNeed[groupOf[item]]++;
                }
            }
        }
        vector<int> itemNodes(n), groupNodes(total);
        iota(itemNodes.begin(), itemNodes.end(), 0);
        iota(groupNodes.begin(), groupNodes.end(), 0);
        vector<int> itemOrder = orderNodes(itemNodes, itemAdj, itemNeed);
        vector<int> groupOrder = orderNodes(groupNodes, groupAdj, groupNeed);
        if ((int)itemOrder.size() != n || (int)groupOrder.size() != total) return {};

        vector<vector<int>> members(total);
        for (int item : itemOrder) members[groupOf[item]].push_back(item);
        vector<int> result;
        for (int g : groupOrder) result.insert(result.end(), members[g].begin(), members[g].end());
        return result;
    }

private:
    vector<int> orderNodes(const vector<int>& nodes, const vector<vector<int>>& adj, vector<int> need) {
        queue<int> q;
        for (int v : nodes) {
            if (need[v] == 0) q.push(v);
        }
        vector<int> order;
        while (!q.empty()) {
            int v = q.front();
            q.pop();
            order.push_back(v);
            for (int w : adj[v]) {
                if (--need[w] == 0) q.push(w);
            }
        }
        return order;
    }
};
