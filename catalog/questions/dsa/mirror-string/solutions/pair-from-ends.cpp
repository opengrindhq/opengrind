#include <string>
using namespace std;

class Solution {
public:
    bool isMirror(string s) {
        const string mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
        int left = 0, right = (int)s.size() - 1;
        while (left <= right) {
            char first = s[left], last = s[right];
            if (mirror.find(first) == string::npos || first != last) return false;
            left++;
            right--;
        }
        return true;
    }
};
