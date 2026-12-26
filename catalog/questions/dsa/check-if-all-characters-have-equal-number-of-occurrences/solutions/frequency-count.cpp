#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool areOccurrencesEqual(string s) {
        vector<int> counts(26, 0);
        for (char letter : s) {
            int count = counts[letter - 'a'] + 1;
            counts[letter - 'a'] = count;
        }
        int target = 0; // 0 means no target yet
        for (int otherCount : counts) {
            if (otherCount > 0) { // a count of 0 is a letter that isn't in s
                if (target == 0) {
                    target = otherCount;
                } else if (otherCount != target) {
                    return false; // two letters with different counts settle it
                }
            }
        }
        return true;
    }
};
