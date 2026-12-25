#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countNumbersWithUniqueDigits(int n) {
        int limit = 1;
        for (int i = 0; i < n; i++) limit *= 10;
        int count = 0;
        for (int x = 0; x < limit; x++) {
            string digits = to_string(x);
            unordered_set<char> seen(digits.begin(), digits.end());
            if (seen.size() == digits.size()) {
                count++;
            }
        }
        return count;
    }
};
