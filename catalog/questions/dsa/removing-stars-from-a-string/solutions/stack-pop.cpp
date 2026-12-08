#include <string>
using namespace std;

class Solution {
public:
    string removeStars(string s) {
        string kept;
        for (char ch : s) {
            if (ch == '*') {
                kept.pop_back();
            } else {
                kept.push_back(ch);
            }
        }
        return kept;
    }
};
