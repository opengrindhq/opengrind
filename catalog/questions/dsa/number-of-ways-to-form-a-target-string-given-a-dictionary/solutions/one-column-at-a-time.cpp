#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numWays(vector<string>& words, string target) {
        const long long MOD = 1000000007LL;
        int width = (int)words[0].size();
        int m = (int)target.size();
        // ways[i]: how many ways there are to spell target[:i] using the columns seen so far.
        vector<long long> ways(m + 1, 0);
        ways[0] = 1;
        for (int k = 0; k < width; k++) {
            // How many words hold each letter in this column.
            long long letterCount[26] = {0};
            for (const string& word : words) letterCount[word[k] - 'a']++;
            for (int i = m; i >= 1; i--) {
                ways[i] = (ways[i] + ways[i - 1] * letterCount[target[i - 1] - 'a']) % MOD;
            }
        }
        return (int)ways[m];
    }
};
