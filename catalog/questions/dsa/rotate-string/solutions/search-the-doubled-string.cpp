#include <string>
using namespace std;

class Solution {
public:
    bool rotateString(string s, string goal) {
        // Every shift of s is a piece of s + s, so one search covers them all.
        return s.size() == goal.size() && (s + s).find(goal) != string::npos;
    }
};
