#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> removeInvalidParentheses(string s) {
        int extraOpen = 0, extraClose = 0;
        for (char ch : s) {
            if (ch == '(') {
                extraOpen++;
            } else if (ch == ')') {
                if (extraOpen > 0) extraOpen--;
                else extraClose++;
            }
        }
        set<string> found;
        string kept;
        walk(s, 0, extraOpen, extraClose, 0, kept, found);
        return vector<string>(found.begin(), found.end());
    }

    void walk(const string& s, size_t i, int dropOpen, int dropClose, int depth, string& kept, set<string>& found) {
        if (i == s.size()) {
            string built = kept;
            if (dropOpen == 0 && dropClose == 0 && depth == 0) found.insert(built);
            return;
        }
        char c = s[i];
        if (c != '(' && c != ')') {
            kept.push_back(c);
            walk(s, i + 1, dropOpen, dropClose, depth, kept, found);
            kept.pop_back();
            return;
        }
        if (c == '(' && dropOpen > 0) walk(s, i + 1, dropOpen - 1, dropClose, depth, kept, found);
        if (c == ')' && dropClose > 0) walk(s, i + 1, dropOpen, dropClose - 1, depth, kept, found);
        if (c == '(') {
            kept.push_back(c);
            walk(s, i + 1, dropOpen, dropClose, depth + 1, kept, found);
            kept.pop_back();
        } else if (depth > 0) {
            kept.push_back(c);
            walk(s, i + 1, dropOpen, dropClose, depth - 1, kept, found);
            kept.pop_back();
        }
    }
};
