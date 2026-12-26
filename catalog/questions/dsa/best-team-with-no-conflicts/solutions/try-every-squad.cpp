#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bestTeamScore(vector<int>& scores, vector<int>& ages) {
        int n = scores.size();
        int best = 0;
        // Each bit of mask says whether that player is in the squad. A mask has room for 62 players.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> squad;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) squad.push_back(i);
            }
            bool clash = false;
            for (int i : squad) {
                for (int j : squad) {
                    if (ages[i] < ages[j] && scores[i] > scores[j]) clash = true;
                }
            }
            if (clash) continue;
            int total = 0;
            for (int i : squad) total += scores[i];
            best = max(best, total);
        }
        return best;
    }
};
