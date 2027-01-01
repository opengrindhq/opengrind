#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> battingStats(vector<int>& bowlers, vector<int>& batsmen) {
        vector<vector<int>> result;
        for (int bat : batsmen) {
            int runs = 0, dots = 0, outs = 0;  // fresh counts for every batsman
            int batDouble = 2 * bat;
            for (int bowl : bowlers) {
                int bowlDouble = 2 * bowl;
                if (bat >= bowlDouble) runs += 6;
                else if (bowl >= batDouble) outs++;
                else if (bat > bowl) runs++;
                else dots++;
            }
            int average = outs > 0 ? runs / outs : 0;
            result.push_back({runs, dots, outs, average});
        }
        return result;
    }
};
