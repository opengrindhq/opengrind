#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string& s, vector<char>& letters, int k) {
        int n = s.size(), total = 0;
        for (int r = 0; r < k; r++) {
            string group;
            for (int i = r; i < n; i += k) group += s[i];
            int best = group.size();
            for (char c : letters) {
                int changes = 0;
                for (char x : group)
                    if (x != c) changes++;
                best = min(best, changes);
            }
            total += best;
        }
        return total;
    }
};
