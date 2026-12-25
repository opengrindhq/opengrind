#include <string>
using namespace std;

class Solution {
public:
    bool isBinary(string bits) {
        for (char ch : bits) {
            if (ch != '0' && ch != '1') return false;
        }
        return true;
    }
};
