#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkOrders(int n, vector<vector<int>>& edges, vector<vector<int>>& orders) {
        vector<bool> results;
        for (auto& order : orders) {
            bool ok = (int)order.size() == n;
            vector<int> pos(n, -1);
            if (ok) {
                for (int i = 0; i < (int)order.size(); i++) {
                    if (pos[order[i]] != -1) {
                        ok = false;
                        break;
                    }
                    pos[order[i]] = i;
                }
            }
            if (ok) {
                for (auto& e : edges) {
                    if (pos[e[0]] >= pos[e[1]]) {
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
