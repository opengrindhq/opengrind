#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftingLetters(string s, vector<int>& shifts) {
        int total = 0;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            // Letter i is moved by every shift from index i onward.
            int full = total + shifts[i];
            total = full % 26;
            s[i] = 'a' + (s[i] - 'a' + total) % 26;
        }
        return s;
    }
};
