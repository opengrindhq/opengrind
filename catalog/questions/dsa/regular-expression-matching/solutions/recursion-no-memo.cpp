#include <string>
using namespace std;

class Solution {
public:
    bool isMatch(string s, string p) {
        this->s = s;
        this->p = p;
        bool answer = go(0, 0);
        return answer;
    }

private:
    string s, p;

    // Does the text from letter i on match the pattern from place j on?
    bool go(int i, int j) {
        int m = s.size(), n = p.size();
        string choice;
        bool matches;
        if (j == n) {
            matches = i == m;
            return matches;
        }
        bool first = i < m && (p[j] == s[i] || p[j] == '.');
        if (j + 1 < n && p[j + 1] == '*') {
            choice = "skip";  // zero copies: move past the letter and its star
            bool skip = go(i, j + 2);
            choice = "take";  // one more copy: use up a letter and stay at the same star
            bool take = !skip && first && go(i + 1, j);
            matches = skip || take;
        } else {
            choice = "match";
            matches = first && go(i + 1, j + 1);
        }
        return matches;
    }
};
