#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countDistinctSubstrings(string s) {
        unordered_set<string> seen;
        int n = s.size();
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                string text = s.substr(start, end - start);
                seen.insert(text);
            }
        }
        return seen.size() + 1;  // the empty substring
    }
};
