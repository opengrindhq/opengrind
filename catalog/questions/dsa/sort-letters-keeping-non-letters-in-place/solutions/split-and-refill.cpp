#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    string sortLetters(string s) {
        string upper, lower;
        for (char c : s) {
            if (c >= 'A' && c <= 'Z') upper += c;
            else if (c >= 'a' && c <= 'z') lower += c;
        }
        sort(upper.begin(), upper.end());
        sort(lower.begin(), lower.end());
        string letters = upper + lower;
        size_t k = 0;
        for (char &c : s) {
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) c = letters[k++];
        }
        return s;
    }
};
