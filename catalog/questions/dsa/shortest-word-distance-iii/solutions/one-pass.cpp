#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestWordDistance(vector<string>& words, string word1, string word2) {
        int best = words.size(), last1 = -1, last2 = -1;
        for (int i = 0; i < (int)words.size(); i++) {
            if (words[i] == word1 && words[i] == word2) {
                if (last1 != -1) best = min(best, i - last1);
                last1 = i;
            } else if (words[i] == word1) {
                last1 = i;
                if (last2 != -1) best = min(best, i - last2);
            } else if (words[i] == word2) {
                last2 = i;
                if (last1 != -1) best = min(best, i - last1);
            }
        }
        return best;
    }
};
