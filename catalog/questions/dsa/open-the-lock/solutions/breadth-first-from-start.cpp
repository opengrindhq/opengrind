#include <queue>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int openLock(vector<string>& deadends, string target) {
        unordered_set<string> blocked(deadends.begin(), deadends.end());
        if (blocked.count("0000")) return -1;
        unordered_map<string, int> turns;
        queue<string> q;
        turns["0000"] = 0;
        q.push("0000");
        while (!q.empty()) {
            string code = q.front();
            q.pop();
            if (code == target) return turns[code];
            for (int wheel = 0; wheel < 4; wheel++) {
                for (int step : {1, 9}) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                    string next = code;
                    next[wheel] = '0' + (code[wheel] - '0' + step) % 10;
                    if (turns.count(next) || blocked.count(next)) continue;
                    turns[next] = turns[code] + 1;
                    q.push(next);
                }
            }
        }
        return -1;
    }
};
