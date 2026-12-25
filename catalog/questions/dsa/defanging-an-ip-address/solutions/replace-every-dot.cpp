#include <string>
using namespace std;

class Solution {
public:
    string defangIPaddr(string address) {
        string out;
        for (size_t i = 0; i < address.size(); i++) {
            char ch = address[i];
            if (ch == '.') {
                out += "[.]";
            } else {
                out += ch;
            }
        }
        return out;
    }
};
