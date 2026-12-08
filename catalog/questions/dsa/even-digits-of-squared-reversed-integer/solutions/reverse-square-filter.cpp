#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reverseSquareEvenDigits(int n) {
        string rev = to_string(n);
        reverse(rev.begin(), rev.end());
        long long r = stoll(rev);
        string s = to_string(r * r);
        string out;
        for (char c : s) {
            if (c == '0' || c == '2' || c == '4' || c == '6' || c == '8') {
                if (!out.empty()) out += ' ';
                out += c;
            }
        }
        return out;
    }
};
