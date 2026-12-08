#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string makeGood(string s) {
        string kept;
        for (char ch : s) {
            if (!kept.empty() && kept.back() != ch &&
                tolower(kept.back()) == tolower(ch)) {
                kept.pop_back();
            } else {
                kept.push_back(ch);
            }
        }
        return kept;
    }
};
