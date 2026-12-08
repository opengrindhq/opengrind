#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeOrder(vector<int>& parent, vector<int>& rebellious) {
        int n = parent.size();
        vector<bool> hasLoyalChild(n, false);
        for (int v = 1; v < n; v++) {
            if (rebellious[v] == 0) hasLoyalChild[parent[v]] = true;
        }
        vector<int> order;
        for (int v = 1; v < n; v++) {
            if (rebellious[v] == 1 && !hasLoyalChild[v]) order.push_back(v);
        }
        return order;
    }
};
