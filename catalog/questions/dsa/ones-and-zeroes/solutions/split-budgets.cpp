#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxForm(vector<string>& strs, int m, int n) {
        // best[z][o]: the most strings that fit into z zeros and o ones.
        vector<vector<int>> best(m + 1, vector<int>(n + 1, 0));
        for (const string& s : strs) {
            int zeros = (int)count(s.begin(), s.end(), '0');
            int ones = (int)s.size() - zeros;
            // Walking down keeps each string to one use.
            for (int z = m; z >= zeros; z--)
                for (int o = n; o >= ones; o--)
                    best[z][o] = max(best[z][o], best[z - zeros][o - ones] + 1);
        }
        return best[m][n];
    }
};
