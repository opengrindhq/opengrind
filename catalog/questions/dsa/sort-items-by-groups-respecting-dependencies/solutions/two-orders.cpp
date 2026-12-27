#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortItems(int n, int m, vector<int>& group, vector<vector<int>>& beforeItems) {
        // Each ungrouped item gets a group of its own, numbered after the real groups.
        vector<int> groupOf(n);
        int spare = m;
        for (int i = 0; i < n; i++) {
            groupOf[i] = group[i] == -1 ? spare++ : group[i];
        }
        int total = spare;

        vector<vector<int>> itemNext(n), groupNext(total);
        vector<int> itemNeed(n, 0), groupNeed(total, 0);
        for (int item = 0; item < n; item++) {
            for (int before : beforeItems[item]) {
                itemNext[before].push_back(item);
                itemNeed[item]++;
                int beforeGroup = groupOf[before];
                int itemGroup = groupOf[item];
                if (beforeGroup != itemGroup) {
                    groupNext[beforeGroup].push_back(itemGroup);
                    groupNeed[itemGroup]++;
                }
            }
        }

        // An order that comes back short means a cycle: some nodes never got their turn.
        vector<int> itemOrder = orderNodes(itemNext, itemNeed);
        vector<int> groupOrder = orderNodes(groupNext, groupNeed);
        if ((int)itemOrder.size() < n || (int)groupOrder.size() < total) return {};

        // Read in item order, so each group's members come out in item order too.
        vector<vector<int>> members(total);
        for (int v : itemOrder) members[groupOf[v]].push_back(v);
        vector<int> result;
        for (int placed : groupOrder) {
            const vector<int>& block = members[placed];
            result.insert(result.end(), block.begin(), block.end());
        }
        return result;
    }

private:
    vector<int> orderNodes(const vector<vector<int>>& nextNodes, vector<int>& need) {
        // One list is both the waiting line and the result. It starts with the free nodes. We walk it from
        // the front, and a node that becomes free is added at the end, so this same loop reaches it later.
        vector<int> order;
        for (int v = 0; v < (int)need.size(); v++) {
            if (need[v] == 0) order.push_back(v);
        }
        for (int at = 0; at < (int)order.size(); at++) {
            for (int w : nextNodes[order[at]]) {
                need[w]--;
                if (need[w] == 0) order.push_back(w);
            }
        }
        return order;
    }
};
