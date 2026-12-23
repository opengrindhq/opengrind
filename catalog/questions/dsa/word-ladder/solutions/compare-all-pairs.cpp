#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
    bool oneApart(const string& a, const string& b) {
        int differ = 0;
        for (size_t k = 0; k < a.size(); k++) differ += a[k] != b[k];
        return differ == 1;
    }

public:
    int ladderLength(string beginWord, string endWord, vector<string>& wordList) {
        vector<string> words = {beginWord};
        int target = -1;
        for (const string& w : wordList) {
            if (w == beginWord) continue;
            if (w == endWord) target = words.size();
            words.push_back(w);
        }
        if (target < 0) return 0;
        int count = words.size();
        vector<vector<int>> links(count);
        for (int i = 0; i < count; i++) {
            for (int j = i + 1; j < count; j++) {
                if (oneApart(words[i], words[j])) {
                    links[i].push_back(j);
                    links[j].push_back(i);
                }
            }
        }
        vector<int> steps(count, 0);
        steps[0] = 1;
        queue<int> queue;
        queue.push(0);
        while (!queue.empty()) {
            int at = queue.front();
            queue.pop();
            if (at == target) return steps[at];
            for (int nxt : links[at]) {
                if (steps[nxt] == 0) {
                    steps[nxt] = steps[at] + 1;
                    queue.push(nxt);
                }
            }
        }
        return 0;
    }
};
