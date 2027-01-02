#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int winningPlayerCount(int n, vector<vector<int>>& pick) {
        int winners = 0;
        for (int i = 0; i < n; i++) {
            vector<int> held(11, 0); // how many balls of each color player i holds
            for (auto& p : pick) {
                int player = p[0], color = p[1];
                if (player == i) {
                    held[color]++;
                }
            }
            int best = *max_element(held.begin(), held.end());
            if (best > i) {
                winners++;
            }
        }
        return winners;
    }
};
