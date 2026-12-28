#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkOrders(int n, vector<vector<int>>& edges, vector<vector<int>>& orders) {
        vector<bool> results;
        for (auto& order : orders) {
            bool ok = (int)order.size() == n;
            vector<int> pos(n, -1);  // pos[item] is where the item sits in this sequence; -1 means not seen yet
            if (ok) {
                for (int i = 0; i < (int)order.size(); i++) {
                    int item = order[i];
                    if (pos[item] != -1) {  // a repeat, so some other item must be missing
                        ok = false;
                        break;
                    }
                    pos[item] = i;
                }
            }
            if (ok) {
                for (auto& edge : edges) {
                    int a = edge[0], b = edge[1];
                    if (pos[a] >= pos[b]) {  // equal only when a is b, and that can't be satisfied either
                        ok = false;
                        break;
                    }
                }
            }
            results.push_back(ok);
        }
        return results;
    }
};
