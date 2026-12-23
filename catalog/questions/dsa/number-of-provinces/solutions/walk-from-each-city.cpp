#include <vector>
using namespace std;

class Solution {
public:
    int findCircleNum(vector<vector<int>>& isConnected) {
        int n = isConnected.size();
        vector<bool> seen(n, false);
        int provinces = 0;
        for (int city = 0; city < n; city++) {
            if (seen[city]) continue;
            provinces++;
            seen[city] = true;
            vector<int> stack = {city};
            while (!stack.empty()) {
                int current = stack.back();
                stack.pop_back();
                // Cities linked to this one that nobody marked yet are in the same province.
                vector<int> found;
                for (int nxt = 0; nxt < n; nxt++) {
                    if (isConnected[current][nxt] && !seen[nxt]) found.push_back(nxt);
                }
                for (int nxt : found) {
                    seen[nxt] = true;
                    stack.push_back(nxt);
                }
            }
        }
        return provinces;
    }
};
