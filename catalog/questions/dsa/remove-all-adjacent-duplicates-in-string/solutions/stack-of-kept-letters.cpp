#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s) {
        string kept;
        for (char ch : s) {
            // Only the last kept letter can sit next to ch, so it is the only one to check.
            if (!kept.empty() && kept.back() == ch) {
                kept.pop_back();
            } else {
                kept.push_back(ch);
            }
        }
        return kept;
    }
};
