#include <queue>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int kSimilarity(string s1, string s2) {
        if (s1 == s2) return 0;
        int n = s1.size();
        unordered_map<string, int> swaps{{s1, 0}};  // every string reached, with the fewest swaps that make it
        queue<string> queue;
        queue.push(s1);
        while (!queue.empty()) {
            string cur = queue.front();
            queue.pop();
            int made = swaps[cur];
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    if (cur[i] == cur[j]) continue;
                    string nxt = cur;
                    swap(nxt[i], nxt[j]);
                    if (nxt == s2) return made + 1;
                    if (swaps.emplace(nxt, made + 1).second) queue.push(nxt);
                }
            }
        }
        return -1;
    }
};
