#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int scoreOfString(string s) {
        int total = 0;
        for (size_t i = 1; i < s.size(); i++) { // the first letter has no letter before it
            int before = s[i - 1];
            int here = s[i];
            int gap = abs(here - before);
            total += gap;
        }
        return total;
    }
};
