#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& arr) {
        int best = 0;
        int n = arr.size();
        for (int mask = 0; mask < (1 << n); mask++) {  // each bit of mask says whether one word is taken
            string joined;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) joined += arr[i];
            }
            unordered_set<char> letters(joined.begin(), joined.end());
            // As many different letters as letters: nothing repeats.
            if (letters.size() == joined.size()) best = max(best, (int)joined.size());
        }
        return best;
    }
};
