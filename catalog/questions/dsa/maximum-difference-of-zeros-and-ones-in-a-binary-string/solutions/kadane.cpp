#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(string s) {
        int n = (int)s.size();
        int first = s[0] == '0' ? 1 : -1;
        int current = first;  // the best score of a substring that ends at place i
        int best = first;
        for (int i = 1; i < n; i++) {
            int worth = s[i] == '0' ? 1 : -1;
            // A substring that ends here either extends the best one before it or starts fresh at this character.
            int extended = current + worth;
            current = max(worth, extended);
            best = max(best, current);
        }
        return best;
    }
};
