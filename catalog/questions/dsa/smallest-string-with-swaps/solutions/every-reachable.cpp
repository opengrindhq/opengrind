#include <string>
#include <vector>
#include <queue>
#include <unordered_set>
#include <algorithm>
using namespace std;

class Solution {
public:
    string smallestStringWithSwaps(string s, vector<vector<int>>& pairs) {
        unordered_set<string> seen = {s};
        queue<string> queue;
        queue.push(s);
        string best = s;
        while (!queue.empty()) {
            string cur = queue.front();
            queue.pop();
            best = min(best, cur);
            vector<string> found;  // strings this one reaches first
            for (auto& p : pairs) {
                int a = p[0], b = p[1];
                string nxt = cur;
                swap(nxt[a], nxt[b]);
                if (seen.insert(nxt).second) {
                    queue.push(nxt);
                    found.push_back(nxt);
                }
            }
        }
        return best;
    }
};
