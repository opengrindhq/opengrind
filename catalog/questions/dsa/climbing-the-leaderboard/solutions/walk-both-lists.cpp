#include <vector>
using namespace std;

class Solution {
public:
    vector<int> climbLeaderboard(vector<int>& leaderboard, vector<int>& scores) {
        vector<int> distinct;
        for (int s : leaderboard) {
            if (distinct.empty() || distinct.back() != s) distinct.push_back(s);
        }
        int top = (int)distinct.size();
        vector<int> ranks;
        for (int s : scores) {
            while (top > 0 && distinct[top - 1] <= s) top--;
            ranks.push_back(top + 1);
        }
        return ranks;
    }
};
