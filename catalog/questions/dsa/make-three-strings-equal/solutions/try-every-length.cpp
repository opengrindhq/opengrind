#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int findMinimumOperations(const string& s1, const string& s2, const string& s3) {
        int total = (int)(s1.size() + s2.size() + s3.size());
        int limit = (int)min({s1.size(), s2.size(), s3.size()});
        for (int keep = limit; keep > 0; keep--) {
            string start1 = s1.substr(0, keep), start2 = s2.substr(0, keep), start3 = s3.substr(0, keep);
            int moves = total - 3 * keep;
            // Longest first: the first length that works deletes the fewest letters.
            if (start1 == start2 && start2 == start3) return moves;
        }
        return -1;
    }
};
