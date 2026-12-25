#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findWinners(vector<vector<int>>& matches) {
        map<int, int> losses;  // keeps its keys in increasing order
        for (const auto& match : matches) {
            int winner = match[0], loser = match[1];
            losses.emplace(winner, 0);
            int lost = losses[loser] + 1;
            losses[loser] = lost;
        }
        vector<int> zero, one;
        for (const auto& [player, total] : losses) {
            if (total == 0) {
                zero.push_back(player);
            } else if (total == 1) {
                one.push_back(player);
            }
        }
        return {zero, one};
    }
};
