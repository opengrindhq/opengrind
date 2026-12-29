#include <algorithm>
using namespace std;

class Solution {
public:
    int maxA(int n) {
        int result = most(n);
        return result;
    }

private:
    int most(int presses) {
        int best = presses;  // type an A with every press
        // The last copy happens after `start` presses. Leave room for select, copy and one paste.
        for (int start = 1; start <= presses - 3; start++) {
            int copies = presses - start - 1;  // the text already there, plus one for each paste
            int kept = most(start);
            int made = kept * copies;
            best = max(best, made);
        }
        return best;
    }
};
