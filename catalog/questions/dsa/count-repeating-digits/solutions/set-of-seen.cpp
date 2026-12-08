#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countRepeatingDigits(int n) {
        string digits = to_string(n);
        unordered_set<char> seen;
        int repeats = 0;
        for (char d : digits) {
            if (seen.count(d)) repeats++;
            else seen.insert(d);
        }
        return repeats;
    }
};
