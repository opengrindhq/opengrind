#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumDeletions(string s) {
        int deletions = 0;  // fewest deletions that balance the part read so far
        int bSeen = 0;  // the b's read so far
        for (char ch : s) {
            if (ch == 'b') {
                bSeen++;  // a b at the end always fits, so it costs nothing yet
            } else {
                int deleteThis = deletions + 1;  // this a goes, on top of the best so far
                int keepThis = bSeen;  // this a stays, so every b before it goes
                deletions = min(deleteThis, keepThis);
            }
        }
        return deletions;
    }
};
