#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findWinners(vector<vector<int>>& matches) {
        map<int, int> losses;
        for (auto& match : matches) {
            losses.emplace(match[0], 0);
            losses[match[1]] += 1;
        }
        vector<int> zero, one;
        for (const auto& entry : losses) {
            if (entry.second == 0) {
                zero.push_back(entry.first);
            } else if (entry.second == 1) {
                one.push_back(entry.first);
            }
        }
        return {zero, one};
    }
};
