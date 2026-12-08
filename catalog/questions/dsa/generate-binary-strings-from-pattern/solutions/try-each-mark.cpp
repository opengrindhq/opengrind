#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> expandPattern(string pattern) {
        vector<string> out;
        go(pattern, 0, out);
        return out;
    }

private:
    void go(string& chars, size_t i, vector<string>& out) {
        if (i == chars.size()) {
            out.push_back(chars);
            return;
        }
        if (chars[i] == '?') {
            for (char digit = '0'; digit <= '1'; digit++) {
                chars[i] = digit;
                go(chars, i + 1, out);
            }
            chars[i] = '?';
        } else {
            go(chars, i + 1, out);
        }
    }
};
