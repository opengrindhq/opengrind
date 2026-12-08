#include <string>
using namespace std;

class Solution {
public:
    int minSwaps(string s) {
        int depth = 0, unmatched = 0;
        for (char c : s) {
            if (c == '[') {
                depth++;
            } else if (depth > 0) {
                depth--;
            } else {
                unmatched++;
            }
        }
        // One swap can fix two unmatched closing brackets, so the answer is the count halved, rounded up.
        return (unmatched + 1) / 2;
    }
};
