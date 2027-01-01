#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countRepeatingDigits(int n) {
        string digits = to_string(n);
        unordered_set<char> seen;
        int repeats = 0;
        for (char digit : digits) {
            if (seen.count(digit)) repeats++;
            else seen.insert(digit);
        }
        return repeats;
    }
};
