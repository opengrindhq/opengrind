#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> battingStats(vector<int>& bowlers, vector<int>& batsmen) {
        vector<vector<int>> result;
        for (int bat : batsmen) {
            int runs = 0, dots = 0, outs = 0;
            for (int bowl : bowlers) {
                if (bat >= 2 * bowl) runs += 6;
                else if (bowl >= 2 * bat) outs++;
                else if (bat > bowl) runs++;
                else dots++;
            }
            int avg = outs ? runs / outs : 0;
            result.push_back({runs, dots, outs, avg});
        }
        return result;
    }
};
