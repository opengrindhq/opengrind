#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    bool isParent(const string& shorter, const string& longer) {
        if (shorter.size() + 1 != longer.size()) return false;
        for (size_t i = 0; i < longer.size(); i++) {
            if (longer.substr(0, i) + longer.substr(i + 1) == shorter) return true;
        }
        return false;
    }

public:
    int longestStrChain(vector<string>& words) {
        // Each different word once, shortest first.
        vector<string> ordered;
        unordered_set<string> seen;
        for (const string& word : words) {
            if (seen.insert(word).second) ordered.push_back(word);
        }
        stable_sort(ordered.begin(), ordered.end(),
                    [](const string& a, const string& b) { return a.size() < b.size(); });
        unordered_map<string, int> best;
        int answer = 0;
        for (const string& word : ordered) {
            vector<string> parents;
            for (const string& other : ordered) {
                if (isParent(other, word)) parents.push_back(other);
            }
            int top = 1;
            for (const string& parent : parents) {
                top = max(top, best[parent] + 1);
            }
            best[word] = top;
            answer = max(answer, top);
        }
        return answer;
    }
};
