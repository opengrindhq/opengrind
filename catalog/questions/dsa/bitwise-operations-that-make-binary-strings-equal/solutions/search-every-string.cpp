#include <queue>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool makeStringsEqual(string s, string target) {
        int n = s.size();
        unordered_set<string> reached = {s};
        queue<string> waiting;
        waiting.push(s);
        while (!waiting.empty()) {
            string current = waiting.front();
            waiting.pop();
            if (current == target) return true;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if (i == j) continue;
                    string moved = current;
                    moved[i] = (current[i] == '1' || current[j] == '1') ? '1' : '0';  // OR
                    moved[j] = current[i] != current[j] ? '1' : '0';                  // XOR
                    if (reached.insert(moved).second) waiting.push(moved);
                }
            }
        }
        return false;
    }
};
