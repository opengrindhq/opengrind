#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reverseVowels(string s) {
        int l = 0, r = (int)s.size() - 1;
        while (l < r) {
            while (l < r && !isVowel(s[l])) {
                l++;
            }
            while (l < r && !isVowel(s[r])) {
                r--;
            }
            if (l < r) {
                swap(s[l], s[r]);
                l++;
                r--;
            }
        }
        return s;
    }

private:
    bool isVowel(char c) {
        return string("aeiouAEIOU").find(c) != string::npos;
    }
};
