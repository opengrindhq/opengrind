#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s) {
        int total = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            unordered_set<char> seen;
            int found = 0;
            for (int end = start; end < n; end++) {
                seen.insert(s[end]);
                if (seen.size() == 3) {
                    found++;
                }
            }
            total += found;
        }
        return total;
    }
};
