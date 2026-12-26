#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int numDifferentIntegers(string word) {
        set<string> seen;
        size_t i = 0;
        size_t n = word.size();
        while (i < n) {
            if (word[i] >= '0' && word[i] <= '9') {
                size_t j = i;
                while (j < n && word[j] >= '0' && word[j] <= '9') j++;
                string digits = word.substr(i, j - i);
                size_t k = 0;
                // Drop leading zeros, but never the last digit, so 00 becomes 0.
                while (k + 1 < digits.size() && digits[k] == '0') k++;
                string stripped = digits.substr(k);
                seen.insert(stripped);
                i = j;
            } else {
                i++;
            }
        }
        return (int)seen.size();
    }
};
