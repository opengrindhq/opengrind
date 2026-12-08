#include <string>
using namespace std;

class Solution {
public:
    int countSegments(string s) {
        int count = 0;
        bool previousIsSpace = true;
        for (char ch : s) {
            if (ch != ' ' && previousIsSpace) {
                count++;
            }
            previousIsSpace = ch == ' ';
        }
        return count;
    }
};
