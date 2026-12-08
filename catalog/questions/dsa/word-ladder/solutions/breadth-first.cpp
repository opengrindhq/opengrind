#include <queue>
#include <string>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int ladderLength(string beginWord, string endWord, vector<string>& wordList) {
        unordered_set<string> unvisited(wordList.begin(), wordList.end());
        if (!unvisited.count(endWord)) return 0;
        unvisited.erase(beginWord);
        queue<pair<string, int>> pending;
        pending.push({beginWord, 1});
        while (!pending.empty()) {
            string word = pending.front().first;
            int steps = pending.front().second;
            pending.pop();
            if (word == endWord) return steps;
            for (size_t i = 0; i < word.size(); i++) {
                string candidate = word;
                for (char letter = 'a'; letter <= 'z'; letter++) {
                    candidate[i] = letter;
                    auto found = unvisited.find(candidate);
                    if (found != unvisited.end()) {
                        unvisited.erase(found);
                        pending.push({candidate, steps + 1});
                    }
                }
            }
        }
        return 0;
    }
};
