#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string sortAlternating(string s) {
        string lower, upper;
        for (char c : s) {
            if (c >= 'a' && c <= 'z') lower += c;
            else upper += c;
        }
        sort(lower.begin(), lower.end());
        sort(upper.begin(), upper.end());
        string out;
        size_t i = 0;
        while (i < lower.size() && i < upper.size()) {
            out += lower[i];
            out += upper[i];
            i++;
        }
        out += lower.substr(i);
        out += upper.substr(i);
        return out;
    }
};
