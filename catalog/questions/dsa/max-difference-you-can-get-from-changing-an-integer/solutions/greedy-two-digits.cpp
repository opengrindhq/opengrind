#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(int num) {
        string s = to_string(num);
        // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
        string high = s;
        char t = 0;
        for (char c : s) {
            if (c != '9') {
                t = c;
                break;
            }
        }
        if (t != 0) {
            for (char& c : high) {
                if (c == t) c = '9';
            }
        }
        // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
        string low = s;
        if (s[0] != '1') {
            char lead = s[0];
            for (char& c : low) {
                if (c == lead) c = '1';
            }
        } else {
            char u = 0;
            for (char c : s) {
                if (c != '0' && c != '1') {
                    u = c;
                    break;
                }
            }
            if (u != 0) {
                for (char& c : low) {
                    if (c == u) c = '0';
                }
            }
        }
        return stoi(high) - stoi(low);
    }
};
