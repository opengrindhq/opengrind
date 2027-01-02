#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getLongestSubsequence(vector<string>& words, vector<int>& groups) {
        vector<int> best;
        vector<int> before;
        int end = 0;
        for (int i = 0; i < (int)words.size(); i++) {
            best.push_back(1);
            before.push_back(-1);
            for (int j = 0; j < i; j++) {
                if (groups[j] != groups[i] && best[j] + 1 > best[i]) {
                    best[i] = best[j] + 1;
                    before[i] = j;
                }
            }
            if (best[i] > best[end]) end = i;
        }
        vector<string> picked;
        while (end != -1) {
            picked.push_back(words[end]);
            end = before[end];
        }
        reverse(picked.begin(), picked.end());
        return picked;
    }
};
