#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxActiveSectionsAfterTrade(string s) {
        vector<char> runChar;
        vector<int> runLen;
        int n = s.size();
        for (int i = 0; i < n;) {
            int j = i;
            while (j < n && s[j] == s[i]) j++;
            runChar.push_back(s[i]);
            runLen.push_back(j - i);
            i = j;
        }
        int ones = count(s.begin(), s.end(), '1');
        int best = 0;
        for (int k = 1; k + 1 < (int)runLen.size(); k++) {
            if (runChar[k] == '1') {
                int left = runLen[k - 1];
                int right = runLen[k + 1];
                int gain = left + right;
                best = max(best, gain);
            }
        }
        return ones + best;
    }
};
