#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkEquivalent(string s1, string s2) {
        return net(flatten(s1)) == net(flatten(s2));
    }

private:
    string flatten(string expr) {
        while (expr.find('(') != string::npos) {
            size_t start = expr.rfind('(');  // the last bracket to open has no bracket inside it
            size_t end = expr.find(')', start);
            string inside = withSign(expr.substr(start + 1, end - start - 1));
            string before = expr.substr(0, start);
            string opened = !before.empty() && before.back() == '-' ? flip(inside) : inside;
            if (!before.empty() && (before.back() == '+' || before.back() == '-')) before.pop_back();
            string shorter = before + opened + expr.substr(end + 1);
            expr = shorter;
        }
        return withSign(expr);
    }

    string withSign(const string& text) {
        return !text.empty() && (text[0] == '+' || text[0] == '-') ? text : "+" + text;
    }

    string flip(const string& text) {
        string out;
        for (char ch : text) {
            if (ch == '+') out += '-';
            else if (ch == '-') out += '+';
            else out += ch;
        }
        return out;
    }

    vector<int> net(const string& flat) {
        vector<int> totals(26, 0);
        for (size_t i = 1; i < flat.size(); i += 2) {  // a sign, a letter, a sign, a letter
            int letter = flat[i] - 'a';
            if (letter >= 0 && letter < 26) totals[letter] += flat[i - 1] == '-' ? -1 : 1;
        }
        return totals;
    }
};
