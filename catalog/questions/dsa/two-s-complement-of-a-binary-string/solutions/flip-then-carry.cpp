#include <string>
using namespace std;

class Solution {
public:
    string twosComplement(string& s) {
        string flipped = "";
        for (char bit : s) flipped.push_back(bit == '0' ? '1' : '0');
        string t = flipped;  // the answer starts as the flipped bits
        int i = (int)t.size() - 1;
        while (i >= 0 && t[i] == '1') {
            t[i] = '0';
            i--;
        }
        if (i >= 0) t[i] = '1';
        return t;
    }
};
