#include <string>
using namespace std;

class Solution {
public:
    string removeConsecutiveDuplicates(string s) {
        string kept;
        for (char ch : s) {
            if (kept.empty() || kept.back() != ch) {
                kept.push_back(ch);
            }
        }
        return kept;
    }
};
