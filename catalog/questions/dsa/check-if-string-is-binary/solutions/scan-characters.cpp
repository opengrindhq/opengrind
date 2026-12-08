#include <string>
using namespace std;

class Solution {
public:
    bool isBinary(string bits) {
        for (char c : bits) {
            if (c != '0' && c != '1') return false;
        }
        return true;
    }
};
