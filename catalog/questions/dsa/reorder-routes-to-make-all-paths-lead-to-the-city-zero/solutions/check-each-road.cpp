#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minReorder(int n, vector<vector<int>>& connections) {
        vector<vector<pair<int, int>>> adjacent(n);
        for (int index = 0; index < (int)connections.size(); index++) {
            int a = connections[index][0], b = connections[index][1];
            adjacent[a].push_back({b, index});
            adjacent[b].push_back({a, index});
        }
        int changes = 0;
        for (int index = 0; index < (int)connections.size(); index++) {
            // Cut this road, then see whether city 0 is still joined to the road's start city.
            int a = connections[index][0];
            unordered_set<int> reached{0};
            vector<int> stack{0};
            while (!stack.empty()) {
                int city = stack.back();
                stack.pop_back();
                for (auto& [nxt, road] : adjacent[city]) {
                    if (road != index && !reached.count(nxt)) {
                        reached.insert(nxt);
                        stack.push_back(nxt);
                    }
                }
            }
            if (reached.count(a)) {
                changes++;
            }
        }
        return changes;
    }
};
