#include <string>
using namespace std;

class Solution {
public:
    bool backspaceCompare(string s, string t) {
        string left_s = typed(s);
        string left_t = typed(t);
        return left_s == left_t;
    }

private:
    static string typed(const string& text) {
        string out;
        for (char ch : text) {
            if (ch == '#') {
                if (!out.empty()) out.pop_back();
            } else {
                out.push_back(ch);
            }
        }
        return out;
    }
};
