#include <string>
using namespace std;

class Solution {
public:
    bool isMirror(string s) {
        const string mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
        string reflection;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            char letter = s[i];
            if (mirror.find(letter) == string::npos) return false;
            reflection.push_back(letter); // its mirror image is the same letter
        }
        return reflection == s;
    }
};
