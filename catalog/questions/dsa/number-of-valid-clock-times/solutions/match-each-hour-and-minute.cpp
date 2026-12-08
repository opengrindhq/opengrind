#include <string>
using namespace std;

class Solution {
public:
    int countTime(string time) {
        return countMatches(time.substr(0, 2), 24) * countMatches(time.substr(3, 2), 60);
    }

private:
    int countMatches(const string& pattern, int limit) {
        int total = 0;
        for (int value = 0; value < limit; value++) {
            char digits[2] = {(char)('0' + value / 10), (char)('0' + value % 10)};
            bool fits = true;
            for (int i = 0; i < 2; i++) {
                if (pattern[i] != '?' && pattern[i] != digits[i]) {
                    fits = false;
                }
            }
            if (fits) {
                total++;
            }
        }
        return total;
    }
};
