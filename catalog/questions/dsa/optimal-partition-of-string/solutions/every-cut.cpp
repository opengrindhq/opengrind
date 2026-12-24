#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int partitionString(string s) {
        int n = s.size();
        vector<int> best(n + 1, 1000000000);  // best[i]: the fewest pieces for the first i letters
        best[0] = 0;
        int start = 0;  // where the last piece of this best cover begins
        for (int i = 1; i <= n; i++) {
            for (int j = 0; j < i; j++) {
                string piece = s.substr(j, i - j);
                unordered_set<char> letters(piece.begin(), piece.end());
                if (letters.size() == piece.size() && best[j] + 1 < best[i]) {
                    best[i] = best[j] + 1;
                    start = j;
                }
            }
        }
        return best[n];
    }
};
