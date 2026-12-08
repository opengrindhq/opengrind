#include <vector>
using namespace std;

class Solution {
public:
    int unhappyFriends(int n, vector<vector<int>>& preferences, vector<vector<int>>& pairs) {
        vector<int> partner(n, 0);
        for (auto& pair : pairs) {
            partner[pair[0]] = pair[1];
            partner[pair[1]] = pair[0];
        }
        // rank[u][v] is where v sits in u's list. Smaller means u likes v more.
        vector<vector<int>> rank(n, vector<int>(n, 0));
        for (int u = 0; u < n; u++) {
            for (int position = 0; position < (int)preferences[u].size(); position++) {
                rank[u][preferences[u][position]] = position;
            }
        }
        int unhappy = 0;
        for (int x = 0; x < n; x++) {
            for (int u : preferences[x]) {
                if (u == partner[x]) break;
                if (rank[u][x] < rank[u][partner[u]]) {
                    unhappy++;
                    break;
                }
            }
        }
        return unhappy;
    }
};
