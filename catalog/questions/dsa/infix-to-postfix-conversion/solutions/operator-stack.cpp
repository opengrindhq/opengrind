#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int rank(char op) {
        if (op == '^') return 3;
        if (op == '*' || op == '/') return 2;
        return 1;
    }

    string toPostfix(string expression) {
        string out;
        vector<char> ops;
        for (char ch : expression) {
            if (ch == '(') {
                ops.push_back(ch);
            } else if (ch == ')') {
                while (ops.back() != '(') {
                    out += ops.back();
                    ops.pop_back();
                }
                ops.pop_back();
            } else if (ch == '+' || ch == '-' || ch == '*' || ch == '/' || ch == '^') {
                while (!ops.empty() && ops.back() != '(' &&
                       (rank(ops.back()) > rank(ch) || (rank(ops.back()) == rank(ch) && ch != '^'))) {
                    out += ops.back();
                    ops.pop_back();
                }
                ops.push_back(ch);
            } else {
                out += ch;
            }
        }
        while (!ops.empty()) {
            out += ops.back();
            ops.pop_back();
        }
        return out;
    }
};
