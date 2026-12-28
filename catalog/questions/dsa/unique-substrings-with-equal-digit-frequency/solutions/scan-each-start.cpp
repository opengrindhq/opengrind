#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countEqualFreqSubstrings(string s) {
        set<string> seen;
        int n = s.size();
        for (int start = 0; start < n; start++) {
            vector<int> counts(10, 0);
            for (int end = start; end < n; end++) {
                int digit = s[end] - '0';
                counts[digit]++;
                int common = 0;  // the count of the first digit present
                bool balanced = true;
                for (int c : counts) {
                    if (c == 0) continue;  // digits not in the substring don't matter
                    if (common == 0) common = c;
                    else if (c != common) { balanced = false; break; }
                }
                if (balanced) {
                    string substring = s.substr(start, end - start + 1);
                    seen.insert(substring);
                }
            }
        }
        return seen.size();
    }
};
