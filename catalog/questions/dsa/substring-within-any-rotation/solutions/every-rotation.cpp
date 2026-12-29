#include <string>
using namespace std;

class Solution {
public:
    bool substringInRotation(string s, string t) {
        int n = s.size(), m = t.size();
        for (int start = 0; start < n; start++) {
            // The rotation that begins at letter `start` of s.
            string front = s.substr(0, start);
            string rest = s.substr(start);
            string rotation = rest + front;
            string window = rotation.substr(0, m);
            if (window == t) return true;
        }
        return false;
    }
};
