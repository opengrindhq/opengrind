#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestIdealString(string s, int k) {
        // best[c] is the longest ideal string seen so far that ends with letter c.
        vector<int> best(26, 0);
        for (char ch : s) {
            int x = ch - 'a';
            int lo = max(0, x - k), hi = min(25, x + k);
            int longest = 0;  // the longest string this letter can follow
            for (int c = lo; c <= hi; c++) longest = max(longest, best[c]);
            best[x] = max(best[x], longest + 1);
        }
        return *max_element(best.begin(), best.end());
    }
};
