#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findWinners(vector<vector<int>>& matches) {
        set<int> players;
        for (const auto& match : matches) {
            players.insert(match[0]);
            players.insert(match[1]);
        }
        vector<int> zero, one;
        for (int player : players) {
            int lost = 0;
            for (const auto& match : matches) {
                if (match[1] == player) {
                    lost++;
                }
            }
            if (lost == 0) {
                zero.push_back(player);
            } else if (lost == 1) {
                one.push_back(player);
            }
        }
        return {zero, one};
    }
};
