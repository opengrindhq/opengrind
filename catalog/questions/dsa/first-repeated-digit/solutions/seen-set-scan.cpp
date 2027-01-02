#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int firstRepeatedDigit(string& digits) {
        vector<bool> seen(10, false);
        for (char c : digits) {
            int d = c - '0';
            if (seen[d]) return d;
            seen[d] = true;
        }
        return -1;
    }
};
