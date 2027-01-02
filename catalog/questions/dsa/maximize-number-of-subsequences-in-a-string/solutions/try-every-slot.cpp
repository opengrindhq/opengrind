#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long maximumSubsequenceCount(string text, string pattern) {
        char first = pattern[0], second = pattern[1];
        long long best = 0;
        // Slot k sits just before position k. The last slot sits after the whole text.
        for (size_t slot = 0; slot <= text.size(); slot++) {
            string withFirst = text.substr(0, slot) + first + text.substr(slot);
            string withSecond = text.substr(0, slot) + second + text.substr(slot);
            long long copiesFirst = countCopies(withFirst, first, second);
            long long copiesSecond = countCopies(withSecond, first, second);
            best = max({best, copiesFirst, copiesSecond});
        }
        return best;
    }

private:
    long long countCopies(const string& s, char first, char second) {
        long long copies = 0, seenFirst = 0;
        for (char ch : s) {
            // Check the second letter before counting the first, so one position never pairs with itself.
            if (ch == second) copies += seenFirst;
            if (ch == first) seenFirst++;
        }
        return copies;
    }
};
