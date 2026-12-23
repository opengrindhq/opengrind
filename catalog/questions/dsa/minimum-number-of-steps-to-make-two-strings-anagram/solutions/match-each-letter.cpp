#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSteps(string s, string t) {
        int n = t.size();
        vector<bool> used(n, false);
        int kept = 0;  // letters of t that have a partner in s
        for (char letter : s) {
            for (int j = 0; j < n; j++) {
                if (!used[j] && t[j] == letter) {
                    used[j] = true;
                    kept++;
                    break;
                }
            }
        }
        return n - kept;  // each letter without a partner takes one step
    }
};
