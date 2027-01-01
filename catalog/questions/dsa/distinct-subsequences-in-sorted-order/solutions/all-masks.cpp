#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> distinctSubsequencesSorted(string s) {
        int n = s.size();
        set<string> found;  // keeps its texts unique and in order
        for (int mask = 0; mask < (1 << n); mask++) {
            // Digit i of the mask says whether to keep the letter at position i.
            vector<int> keep(n);
            for (int i = 0; i < n; i++) keep[i] = mask >> i & 1;
            string text;
            for (int i = 0; i < n; i++) {
                if (keep[i]) text += s[i];
            }
            found.insert(text);
        }
        return vector<string>(found.begin(), found.end());
    }
};
