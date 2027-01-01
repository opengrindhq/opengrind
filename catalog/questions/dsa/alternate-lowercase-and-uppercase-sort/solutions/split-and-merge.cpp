#include <algorithm>
#include <string>
using namespace std;

class Solution {
    void splitAndSort(const string& s, string& low, string& up) {
        for (char c : s) {
            if (c >= 'a' && c <= 'z') low += c;
            else up += c;
        }
        sort(low.begin(), low.end());
        sort(up.begin(), up.end());
    }

public:
    string sortAlternating(string s) {
        string lower, upper;
        splitAndSort(s, lower, upper);

        string out;
        size_t i = 0;
        while (i < lower.size() && i < upper.size()) {
            out += lower[i];
            out += upper[i];
            i++;
        }
        // At most one of these two loops runs: one list is already used up.
        while (i < lower.size()) out += lower[i++];
        while (i < upper.size()) out += upper[i++];
        return out;
    }
};
