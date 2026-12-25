#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numWays(vector<string>& words, string target) {
        const long long MOD = 1000000007LL;
        int width = (int)words[0].size();
        // letterCount[k][code]: how many words hold that letter in column k.
        vector<vector<long long>> letterCount(width, vector<long long>(26, 0));
        for (const string& word : words) {
            for (int k = 0; k < width; k++) letterCount[k][word[k] - 'a']++;
        }
        // ends[k]: how many ways there are to spell the letters so far, with the latest one taken from column k.
        vector<long long> ends(width);
        for (int k = 0; k < width; k++) ends[k] = letterCount[k][target[0] - 'a'];
        for (int i = 1; i < (int)target.size(); i++) {
            int code = target[i] - 'a';
            vector<long long> newEnds(width);
            for (int k = 0; k < width; k++) {
                // A column can only follow the columns before it, so add up all of those again for each column.
                long long total = 0;
                for (int j = 0; j < k; j++) total += ends[j];
                long long count = letterCount[k][code];
                newEnds[k] = total * count % MOD;
            }
            ends = newEnds;
        }
        long long answer = 0;
        for (long long ways : ends) answer = (answer + ways) % MOD;
        return (int)answer;
    }
};
