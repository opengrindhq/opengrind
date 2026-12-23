#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestStrChain(vector<string>& words) {
        vector<string> ordered = words;
        stable_sort(ordered.begin(), ordered.end(),
                    [](const string& a, const string& b) { return a.size() < b.size(); });
        unordered_map<string, int> best;  // word -> the longest chain that ends at it
        int answer = 0;
        for (const string& word : ordered) {
            vector<string> shorter;
            for (size_t i = 0; i < word.size(); i++) {
                shorter.push_back(word.substr(0, i) + word.substr(i + 1));
            }
            int top = 1;  // the word alone
            for (const string& parent : shorter) {
                auto it = best.find(parent);
                if (it != best.end()) {
                    top = max(top, it->second + 1);
                }
            }
            best[word] = max(best[word], top);
            answer = max(answer, best[word]);
        }
        return answer;
    }
};
