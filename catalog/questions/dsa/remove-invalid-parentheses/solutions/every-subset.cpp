#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> removeInvalidParentheses(string s) {
        vector<int> spots;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '(' || s[i] == ')') spots.push_back(i);
        }
        int best = s.size() + 1;
        set<string> found;
        for (int mask = 0; mask < (1 << spots.size()); mask++) {
            set<int> drop;
            for (int j = 0; j < (int)spots.size(); j++) {
                if (mask >> j & 1) drop.insert(spots[j]);
            }
            if ((int)drop.size() > best) continue;
            string kept;
            for (int i = 0; i < (int)s.size(); i++) {
                if (!drop.count(i)) kept.push_back(s[i]);
            }
            int depth = 0;
            bool valid = true;
            for (char c : kept) {
                if (c == '(') {
                    depth++;
                } else if (c == ')') {
                    depth--;
                    if (depth < 0) {
                        valid = false;
                        break;
                    }
                }
            }
            if (!valid || depth != 0) continue;
            if ((int)drop.size() < best) {
                best = drop.size();
                found.clear();
            }
            found.insert(kept);
        }
        return vector<string>(found.begin(), found.end());
    }
};
