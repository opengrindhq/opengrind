#include <string>
using namespace std;

class Solution {
public:
    int classifyCharacterCase(char ch) {
        if (ch >= 'A' && ch <= 'Z') return 1;
        if (ch >= 'a' && ch <= 'z') return 0;
        return -1;
    }
};
