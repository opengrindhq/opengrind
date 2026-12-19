#include <string>
using namespace std;

class Solution {
public:
    int numDecodings(string s) {
        return countFrom(s, 0);
    }

private:
    // The ways to cut the digits from position i to the end.
    int countFrom(const string& s, int i) {
        int n = s.size();
        if (i == n) {
            return 1;  // nothing is left: the cut is finished, which is one way
        }
        if (s[i] == '0') {
            return 0;  // no piece starts with 0
        }
        string piece = s.substr(i, 1);  // the first piece: one digit
        int rest = countFrom(s, i + 1);
        int total = rest;
        if (i + 1 < n && stoi(s.substr(i, 2)) >= 10 && stoi(s.substr(i, 2)) <= 26) {
            piece = s.substr(i, 2);  // or two digits, a code from 10 to 26
            rest = countFrom(s, i + 2);
            total += rest;
        }
        return total;
    }
};
