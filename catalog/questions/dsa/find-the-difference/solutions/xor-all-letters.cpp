#include <string>
using namespace std;

class Solution {
public:
    char findTheDifference(const string& s, const string& t) {
        // Two copies of a letter flip the same bits twice, so only the added letter's code is left.
        int result = 0;
        for (char letter : s) {
            int code = letter;
            result ^= code;
        }
        for (char letter : t) {
            int code = letter;
            result ^= code;
        }
        return (char)result;
    }
};
