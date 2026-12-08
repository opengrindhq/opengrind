#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string rearrangeMinAscii(string s) {
        sort(s.begin(), s.end());
        return s;
    }
};
