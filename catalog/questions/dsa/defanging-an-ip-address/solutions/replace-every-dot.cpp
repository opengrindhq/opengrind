#include <string>
using namespace std;

class Solution {
public:
    string defangIPaddr(string address) {
        string out;
        out.reserve(address.size() + 2 * 3);
        for (char ch : address) {
            if (ch == '.') {
                out += "[.]";
            } else {
                out += ch;
            }
        }
        return out;
    }
};
