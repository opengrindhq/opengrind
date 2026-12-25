#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> climbLeaderboard(vector<int>& leaderboard, vector<int>& scores) {
        vector<int> ranks;
        for (int s : scores) {
            unordered_set<int> above;
            for (int x : leaderboard) {
                if (x > s) above.insert(x);
            }
            ranks.push_back((int)above.size() + 1);
        }
        return ranks;
    }
};
