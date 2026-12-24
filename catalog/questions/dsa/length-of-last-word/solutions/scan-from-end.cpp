#include <string>
using namespace std;

class Solution {
public:
    int lengthOfLastWord(string s) {
        int end = (int)s.size() - 1;
        while (s[end] == ' ') end--;
        int start = end;
        while (start >= 0 && s[start] != ' ') start--;
        int length = end - start; // start is one place before the word, so nothing to add
        return length;
    }
};
