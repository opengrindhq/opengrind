#include <string>
using namespace std;

class Solution {
public:
    bool substringInRotation(string s, string t) {
        if (t.size() > s.size()) return false;
        return (s + s).find(t) != string::npos;
    }
};
