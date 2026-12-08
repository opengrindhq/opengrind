#include <string>
using namespace std;

class Solution {
public:
    string twosComplement(string& s) {
        string t = s;
        for (char& c : t) c = c == '0' ? '1' : '0';
        int i = (int)t.size() - 1;
        while (i >= 0 && t[i] == '1') { t[i] = '0'; i--; }
        if (i >= 0) t[i] = '1';
        return t;
    }
};
