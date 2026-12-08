#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reversePrefix(string word, char ch) {
        size_t i = word.find(ch);
        if (i == string::npos) {
            return word;
        }
        reverse(word.begin(), word.begin() + i + 1);
        return word;
    }
};
