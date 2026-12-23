#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findAllConcatenatedWordsInADict(vector<string>& words) {
        vector<string> byLength = words;
        stable_sort(byLength.begin(), byLength.end(),
                    [](const string& a, const string& b) { return a.size() < b.size(); });
        unordered_set<string> shorter;
        vector<string> result;
        for (const string& w : byLength) {
            vector<bool> reach = {true};  // reach[i]: the first i letters split into words already in the set
            for (size_t end = 1; end <= w.size(); end++) {
                bool found = false;
                for (size_t start = 0; start < end; start++) {
                    string piece = w.substr(start, end - start);
                    if (reach[start] && shorter.count(piece)) {
                        found = true;
                        break;
                    }
                }
                reach.push_back(found);
            }
            if (reach[w.size()]) result.push_back(w);
            shorter.insert(w);  // only now, so w is never its own piece
        }
        return result;
    }
};
