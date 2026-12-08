#include <string>
using namespace std;

class Solution {
public:
    bool isMirror(string s) {
        const string mirror = "AHIMOTUVWXY";
        int left = 0, right = (int)s.size() - 1;
        while (left <= right) {
            if (mirror.find(s[left]) == string::npos || s[left] != s[right]) return false;
            left++;
            right--;
        }
        return true;
    }
};
