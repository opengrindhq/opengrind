#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> platesBetweenCandles(string s, vector<vector<int>>& queries) {
        int n = s.size();
        // platesBefore[i] counts the plates in s[0..i-1].
        vector<int> platesBefore(n + 1, 0);
        for (int i = 0; i < n; i++) {
            platesBefore[i + 1] = platesBefore[i] + (s[i] == '*' ? 1 : 0);
        }
        // nextCandle[i] is the first candle at or after i, or n if there is none.
        vector<int> nextCandle(n + 1, n);
        for (int i = n - 1; i >= 0; i--) {
            nextCandle[i] = (s[i] == '|') ? i : nextCandle[i + 1];
        }
        // prevCandle[i] is the last candle at or before i, or -1 if there is none.
        vector<int> prevCandle(n, -1);
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (s[i] == '|') last = i;
            prevCandle[i] = last;
        }
        vector<int> answers;
        for (auto &q : queries) {
            int a = nextCandle[q[0]];
            int b = prevCandle[q[1]];
            answers.push_back(a < b ? platesBefore[b] - platesBefore[a + 1] : 0);
        }
        return answers;
    }
};
