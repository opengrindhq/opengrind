#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> palindromicSubstrings(string s) {
        set<string> found;  // keeps its strings in dictionary order
        int n = s.size();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                string piece = s.substr(start, end - start + 1);
                int lo = start, hi = end;
                while (lo < hi && s[lo] == s[hi]) {
                    lo++;
                    hi--;
                }
                if (lo >= hi) found.insert(piece);
            }
        }
        return vector<string>(found.begin(), found.end());
    }
};
