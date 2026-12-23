#include <string>
using namespace std;

class Solution {
    // The letter for a group whose arguments are only t, f and commas.
    char value(const string& group) {
        char op = group[0];
        bool result = op == '&';
        for (char c : group) {
            if (c != 't' && c != 'f') continue;
            bool v = c == 't';
            if (op == '!') {
                result = !v;
            } else if (op == '&') {
                result = result && v;
            } else {
                result = result || v;
            }
        }
        return result ? 't' : 'f';
    }

public:
    bool parseBoolExpr(string expression) {
        string s = expression;
        while (s.size() > 1) {
            string finished;
            int start = -1;  // the latest operator, while its group could still be an innermost one
            int copied = 0;  // everything before here is already in finished
            for (int i = 0; i < (int)s.size(); i++) {
                char ch = s[i];
                if (ch == '&' || ch == '|' || ch == '!') {
                    start = i;
                } else if (ch == ')' && start >= 0) {
                    // No operator stands between start and this bracket, so this is an innermost group.
                    finished += s.substr(copied, start - copied);
                    finished += value(s.substr(start, i - start + 1));
                    copied = i + 1;
                    start = -1;
                }
            }
            finished += s.substr(copied);
            s = finished;
        }
        return s == "t";
    }
};
