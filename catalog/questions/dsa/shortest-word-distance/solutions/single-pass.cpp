#include <cstdlib>
#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<string>& words, string word1, string word2) {
        int last1 = -1, last2 = -1;
        int best = (int)words.size();
        for (int i = 0; i < (int)words.size(); i++) {
            if (words[i] == word1) last1 = i;
            else if (words[i] == word2) last2 = i;
            if (last1 >= 0 && last2 >= 0) {
                int gap = abs(last1 - last2);
                best = min(best, gap);
            }
        }
        return best;
    }
};
