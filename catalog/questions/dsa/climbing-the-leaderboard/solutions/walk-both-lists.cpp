#include <vector>
using namespace std;

class Solution {
public:
    vector<int> climbLeaderboard(vector<int>& leaderboard, vector<int>& scores) {
        vector<int> distinct;
        for (int s : leaderboard) {
            if (distinct.empty() || distinct.back() != s) distinct.push_back(s);
        }
        int above = (int)distinct.size();
        vector<int> ranks;
        for (int s : scores) {
            while (above > 0 && distinct[above - 1] <= s) above--;
            ranks.push_back(above + 1);
        }
        return ranks;
    }
};
