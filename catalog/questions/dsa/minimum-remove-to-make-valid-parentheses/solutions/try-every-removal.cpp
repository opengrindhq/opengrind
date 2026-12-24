#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string minRemoveToMakeValid(string s) {
        vector<int> brackets;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '(' || s[i] == ')') brackets.push_back(i);
        }
        int fewest = (int)brackets.size() + 1;  // more than there are, so the first valid string always beats it
        string best;
        for (long long mask = 0; mask < (1LL << brackets.size()); mask++) {
            unordered_set<int> drop;
            for (int b = 0; b < (int)brackets.size(); b++) {
                if (mask >> b & 1) drop.insert(brackets[b]);
            }
            int removed = (int)drop.size();
            if (removed >= fewest) continue;
            string kept;
            for (int i = 0; i < (int)s.size(); i++) {
                if (!drop.count(i)) kept += s[i];
            }
            int depth = 0;
            for (char c : kept) {
                if (c == '(') {
                    depth++;
                } else if (c == ')') {
                    depth--;
                    if (depth < 0) break;  // a closing bracket with nothing open before it
                }
            }
            if (depth == 0) {
                fewest = removed;
                best = kept;
            }
        }
        return best;
    }
};
