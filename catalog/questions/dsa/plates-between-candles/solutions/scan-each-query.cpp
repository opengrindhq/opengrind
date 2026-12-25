#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> platesBetweenCandles(string s, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto &q : queries) {
            int l = q[0], r = q[1];
            bool seenCandle = false;
            int pending = 0;
            int total = 0;
            // Walk the part of the row, collecting plates after the first candle; a candle closes them.
            for (int i = l; i <= r; i++) {
                if (s[i] == '|') {
                    total += pending;
                    pending = 0;
                    seenCandle = true;
                } else if (seenCandle) {
                    pending++;
                }
            }
            answers.push_back(total);
        }
        return answers;
    }
};
