#include <functional>
#include <queue>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int openLock(vector<string>& deadends, string target) {
        unordered_set<string> blocked(deadends.begin(), deadends.end());
        if (blocked.count("0000")) return -1;
        unordered_map<string, int> best;
        priority_queue<pair<int, string>, vector<pair<int, string>>, greater<pair<int, string>>> heap;
        best["0000"] = 0;
        heap.push({0, "0000"});
        while (!heap.empty()) {
            auto [cost, code] = heap.top();
            heap.pop();
            if (code == target) return cost;
            if (cost > best[code]) continue;  // a cheaper route to this code was already found
            for (int wheel = 0; wheel < 4; wheel++) {
                int digit = code[wheel] - '0';
                for (int step : {1, 9}) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                    string nxt = code;
                    nxt[wheel] = '0' + (digit + step) % 10;
                    if (blocked.count(nxt)) continue;
                    if (!best.count(nxt) || cost + 1 < best[nxt]) {
                        best[nxt] = cost + 1;
                        heap.push({cost + 1, nxt});
                    }
                }
            }
        }
        return -1;
    }
};
