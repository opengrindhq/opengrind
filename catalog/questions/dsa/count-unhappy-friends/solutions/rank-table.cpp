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
        // rank[person][other] is where other sits in person's list. Smaller means liked more.
        vector<vector<int>> rank(n, vector<int>(n, 0));
        for (int person = 0; person < n; person++) {
            for (int place = 0; place < (int)preferences[person].size(); place++) {
                rank[person][preferences[person][place]] = place;
            }
        }
        int unhappy = 0;
        for (int x = 0; x < n; x++) {
            // Only the people x ranks above its partner are worth checking.
            for (int u : preferences[x]) {
                if (u == partner[x]) break;
                int xRank = rank[u][x];
                int partnerRank = rank[u][partner[u]];
                if (xRank < partnerRank) {  // u would rather be with x too
                    unhappy++;
                    break;
                }
            }
        }
        return unhappy;
    }
};
