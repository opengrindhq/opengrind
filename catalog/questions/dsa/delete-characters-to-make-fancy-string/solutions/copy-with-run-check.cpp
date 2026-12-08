#include <string>
using namespace std;

class Solution {
public:
    string makeFancyString(string s) {
        string out;
        for (char ch : s) {
            size_t k = out.size();
            if (k >= 2 && out[k - 1] == ch && out[k - 2] == ch) {
                continue;
            }
            out.push_back(ch);
        }
        return out;
    }
};
