#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maximumLength(string s) {
        int n = (int)s.size();
        int best = -1;
        // Three copies need three starts, so the length is at most n - 2.
        for (int size = 1; size <= n - 2; size++) {
            int counts[26] = {};
            int start = 0;  // where the current block of one letter begins
            for (int end = 0; end < n; end++) {
                if (s[end] != s[start]) start = end;
                // A copy ends here when the block has reached at least this size.
                if (end - start + 1 >= size) counts[s[end] - 'a']++;
            }
            int most = *max_element(counts, counts + 26);
            if (most >= 3) best = size;
        }
        return best;
    }
};
