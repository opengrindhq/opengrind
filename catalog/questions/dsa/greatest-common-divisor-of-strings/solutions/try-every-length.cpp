#include <algorithm>
#include <string>
using namespace std;

class Solution {
    bool builds(const string& piece, const string& s) {
        string built;
        while (built.size() < s.size()) {
            built += piece;
        }
        return built == s;
    }

public:
    string gcdOfStrings(string str1, string str2) {
        int n = (int)str1.size(), m = (int)str2.size();
        for (int k = min(n, m); k > 0; k--) {
            string piece = str1.substr(0, k);
            int over1 = n % k, over2 = m % k;
            if (over1 == 0 && over2 == 0) {
                if (builds(piece, str1) && builds(piece, str2)) {
                    return piece;
                }
            }
        }
        return "";
    }
};
