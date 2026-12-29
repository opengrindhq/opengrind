#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDeleteOperations(string s) {
        int n = (int)s.size();
        vector<int> best(n, 0);       // best[i]: the most operations for the letters from place i on
        vector<int> below(n + 1, 0);  // the row of match for place i + 1
        for (int i = n - 1; i >= 0; i--) {
            vector<int> match(n + 1, 0);  // match[j]: how many letters in a row are the same from i and from j
            for (int j = i + 1; j < n; j++) {
                if (s[i] == s[j]) {
                    int after = below[j + 1];
                    int same = 1 + after;
                    match[j] = same;
                }
            }
            best[i] = 1;  // delete everything from place i on
            for (int size = 1; size <= (n - i) / 2; size++) {
                int rest = i + size;
                if (match[rest] >= size) {
                    int total = 1 + best[rest];
                    best[i] = max(best[i], total);
                }
            }
            below = match;
        }
        return best[0];
    }
};
