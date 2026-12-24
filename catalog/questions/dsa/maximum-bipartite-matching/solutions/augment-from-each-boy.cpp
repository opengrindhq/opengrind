#include <vector>
using namespace std;

class Solution {
public:
    int maxMatching(int n, int m, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n + 1);
        for (auto& e : edges) adj[e[0]].push_back(e[1]);
        vector<int> matchGirl(m + 1, 0);
        int result = 0;
        for (int newcomer = 1; newcomer <= n; newcomer++) {
            vector<bool> seen(m + 1, false);
            bool paired = tryBoy(newcomer, adj, matchGirl, seen);
            if (paired) result++;
        }
        return result;
    }

private:
    bool tryBoy(int boy, vector<vector<int>>& adj, vector<int>& matchGirl, vector<bool>& seen) {
        for (int girl : adj[boy]) {
            if (seen[girl]) continue;
            seen[girl] = true;
            int partner = matchGirl[girl];
            if (partner == 0 || tryBoy(partner, adj, matchGirl, seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }
};
