#include <string>
using namespace std;

class Solution {
public:
    int countSegments(string s) {
        int count = 0;
        bool previousIsSpace = true;  // as if a space stood before the string
        for (char ch : s) {
            if (ch != ' ' && previousIsSpace) {
                count++;
            }
            previousIsSpace = ch == ' ';
        }
        return count;
    }
};
