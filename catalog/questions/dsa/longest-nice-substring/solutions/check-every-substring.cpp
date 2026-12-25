#include <cctype>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    string longestNiceSubstring(string s) {
        string best = "";
        for (int i = 0; i < (int)s.size(); i++) {
            for (int j = i + 1; j <= (int)s.size(); j++) {
                string part = s.substr(i, j - i);
                unordered_set<char> letters(part.begin(), part.end());
                if (part.size() > best.size() && isNice(part, letters)) {
                    best = part;
                }
            }
        }
        return best;
    }

private:
    bool isNice(const string& part, const unordered_set<char>& letters) {
        for (char ch : part) {
            char other = islower(ch) ? toupper(ch) : tolower(ch);
            if (!letters.count(other)) return false;
        }
        return true;
    }
};
