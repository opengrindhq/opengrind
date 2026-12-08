#include <string>
using namespace std;

class Solution {
public:
    string truncateSentence(string s, int k) {
        int count = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == ' ' && ++count == k) {
                return s.substr(0, i);
            }
        }
        return s;
    }
};
