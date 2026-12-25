#include <string>
using namespace std;

class Solution {
public:
    bool canMakeSubsequence(string str1, string str2) {
        size_t j = 0;
        for (char c : str1) {
            if (j == str2.size()) break;
            char bumped = c == 'z' ? 'a' : c + 1;
            if (str2[j] == c || str2[j] == bumped) j++;
        }
        return j == str2.size();
    }
};
