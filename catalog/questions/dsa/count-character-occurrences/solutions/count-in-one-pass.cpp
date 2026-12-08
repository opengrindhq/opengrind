#include <string>
using namespace std;

class Solution {
public:
    int countChar(const string& s, char c) {
        int count = 0;
        for (char ch : s) {
            if (ch == c) count++;
        }
        return count;
    }
};
