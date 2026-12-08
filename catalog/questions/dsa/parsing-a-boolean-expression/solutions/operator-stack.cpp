#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool parseBoolExpr(string expression) {
        if (expression.size() == 1) {
            return expression == "t";
        }
        // Each open group keeps its operator and the values finished so far inside it.
        vector<pair<char, vector<bool>>> groups;
        for (char ch : expression) {
            if (ch == '&' || ch == '|' || ch == '!') {
                groups.push_back(make_pair(ch, vector<bool>()));
            } else if (ch == 't' || ch == 'f') {
                groups.back().second.push_back(ch == 't');
            } else if (ch == ')') {
                char op = groups.back().first;
                vector<bool> values = groups.back().second;
                groups.pop_back();
                bool result;
                if (op == '!') {
                    result = !values[0];
                } else if (op == '&') {
                    result = true;
                    for (bool v : values) result = result && v;
                } else {
                    result = false;
                    for (bool v : values) result = result || v;
                }
                if (groups.empty()) {
                    return result;
                }
                groups.back().second.push_back(result);
            }
        }
        return false;
    }
};
