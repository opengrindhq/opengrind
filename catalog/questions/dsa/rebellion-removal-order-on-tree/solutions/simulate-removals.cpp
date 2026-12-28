#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeOrder(vector<int>& parent, vector<int>& rebellious) {
        int n = parent.size();
        vector<int> par = parent;
        vector<unordered_set<int>> kids(n);
        for (int v = 1; v < n; v++) kids[par[v]].insert(v);
        vector<bool> gone(n, false);
        vector<int> order;
        while (true) {
            vector<int> loyalKids(n, 0);
            for (int x = 0; x < n; x++) {
                for (int c : kids[x]) {
                    if (rebellious[c] == 0) loyalKids[x]++;
                }
            }
            int pick = -1;
            for (int v = 1; v < n; v++) {
                if (!gone[v] && rebellious[v] == 1 && loyalKids[v] == 0) {
                    pick = v;
                    break;
                }
            }
            if (pick == -1) return order;
            order.push_back(pick);
            gone[pick] = true;
            int up = par[pick];
            unordered_set<int> moved;
            moved.swap(kids[pick]);
            kids[up].erase(pick);
            for (int c : moved) {
                par[c] = up;
                kids[up].insert(c);
            }
        }
    }
};
