#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> validArrangement(vector<vector<int>>& pairs) {
        unordered_map<int, vector<int>> leaving;
        unordered_map<int, int> balance;
        for (auto& p : pairs) {
            leaving[p[0]].push_back(p[1]);
            balance[p[0]]++;
            balance[p[1]]--;
        }
        int first = pairs[0][0];
        for (auto& entry : balance) {
            if (entry.second == 1) {
                first = entry.first;
                break;
            }
        }

        vector<int> stack{first}, route;
        while (!stack.empty()) {
            int v = stack.back();
            if (!leaving[v].empty()) {
                int next = leaving[v].back();
                leaving[v].pop_back();
                stack.push_back(next);
            } else {
                route.push_back(v);
                stack.pop_back();
            }
        }
        reverse(route.begin(), route.end());

        vector<vector<int>> result;
        for (size_t i = 0; i + 1 < route.size(); i++) {
            result.push_back({route[i], route[i + 1]});
        }
        return result;
    }
};
