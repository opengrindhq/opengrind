#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> battingStats(vector<int>& bowlers, vector<int>& batsmen) {
        vector<vector<string>> card;
        for (int bat : batsmen) {
            vector<string> row;
            int batDouble = 2 * bat;
            for (int bowl : bowlers) {
                int bowlDouble = 2 * bowl;
                string ball;
                if (bat >= bowlDouble) ball = "six";
                else if (bowl >= batDouble) ball = "out";
                else if (bat > bowl) ball = "one";
                else ball = "dot";
                row.push_back(ball);
            }
            card.push_back(row);
        }
        vector<vector<int>> result;
        for (const vector<string>& row : card) {
            int sixes = count(row.begin(), row.end(), "six");
            int ones = count(row.begin(), row.end(), "one");
            int dots = count(row.begin(), row.end(), "dot");
            int outs = count(row.begin(), row.end(), "out");
            int runs = 6 * sixes + ones;
            int average = outs > 0 ? runs / outs : 0;
            result.push_back({runs, dots, outs, average});
        }
        return result;
    }
};
