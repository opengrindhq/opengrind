#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDistance(string word) {
        const int FREE = 26;
        vector<vector<int>> gap(27, vector<int>(27, 0));
        for (int a = 0; a < 26; a++)
            for (int b = 0; b < 26; b++)
                gap[a][b] = abs(a / 6 - b / 6) + abs(a % 6 - b % 6);
        vector<vector<int>> best(27, vector<int>(27, 0));
        for (int i = (int)word.size() - 1; i >= 1; i--) {
            int c = word[i] - 'A';
            vector<vector<int>> next(27, vector<int>(27, 0));
            for (int last = 0; last < 27; last++)
                for (int other = 0; other < 27; other++)
                    next[last][other] = min(gap[last][c] + best[c][other], gap[other][c] + best[c][last]);
            best = next;
        }
        return best[word[0] - 'A'][FREE];
    }
};
