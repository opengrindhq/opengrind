#include <string>
using namespace std;

class Solution {
public:
    string decodeAtIndex(string s, int k) {
        long long size = 0;
        for (char ch : s) {
            size = (ch >= '2' && ch <= '9') ? size * (ch - '0') : size + 1;
        }
        long long t = k - 1;
        for (int i = (int)s.size() - 1; i >= 0; i--) {
            char ch = s[i];
            if (ch >= '2' && ch <= '9') {
                size /= (ch - '0');
                t %= size;
            } else {
                if (t == size - 1) {
                    return string(1, ch);
                }
                size--;
            }
        }
        return "";
    }
};
