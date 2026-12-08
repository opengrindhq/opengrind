#include <vector>
using namespace std;

class Solution {
public:
    int maxMatching(int n, int m, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) adj[e[0]].push_back(e[1]);
        vector<int> matchGirl(m + 1, 0);
        int result = 0;
        for (int boy = 1; boy <= n; boy++) {
            vector<bool> seen(m + 1, false);
            if (tryBoy(boy, adj, matchGirl, seen)) result++;
        }
        return result;
    }

private:
    bool tryBoy(int boy, vector<vector<int>>& adj, vector<int>& matchGirl, vector<bool>& seen) {
        for (int girl : adj[boy]) {
            if (seen[girl]) continue;
            seen[girl] = true;
            if (matchGirl[girl] == 0 || tryBoy(matchGirl[girl], adj, matchGirl, seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }
};
