#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countEqualFreqSubstrings(string s) {
        set<string> seen;
        int n = s.size();
        for (int i = 0; i < n; i++) {
            vector<int> counts(10, 0);
            for (int j = i; j < n; j++) {
                counts[s[j] - '0']++;
                int common = 0;
                bool balanced = true;
                for (int c : counts) {
                    if (c == 0) continue;
                    if (common == 0) common = c;
                    else if (c != common) { balanced = false; break; }
                }
                if (balanced) seen.insert(s.substr(i, j - i + 1));
            }
        }
        return seen.size();
    }
};
