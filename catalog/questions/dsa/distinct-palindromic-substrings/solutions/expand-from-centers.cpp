#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> palindromicSubstrings(string s) {
        set<string> found;  // keeps its strings in dictionary order
        int n = s.size();
        // An even center number sits on a letter; an odd one sits in the gap between two letters.
        for (int center = 0; center < 2 * n - 1; center++) {
            int left = center / 2;
            int right = left + center % 2;
            int lo = left, hi = right;
            while (lo >= 0 && hi < n && s[lo] == s[hi]) {
                found.insert(s.substr(lo, hi - lo + 1));
                lo--;
                hi++;
            }
        }
        return vector<string>(found.begin(), found.end());
    }
};
