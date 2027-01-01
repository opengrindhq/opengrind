#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countDiPermutations(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // ways[i][j]: arrangements that fit the first i letters and whose last number has rank j.
        vector<vector<long long>> ways(n + 1, vector<long long>(n + 1, 0));
        ways[0][0] = 1;
        for (int i = 0; i < n; i++) {
            char letter = s[i];
            for (int j = 0; j <= i + 1; j++) {
                // The ranks the last number could have had before rank j was put after it.
                int low = letter == 'I' ? 0 : j;
                int high = letter == 'I' ? j - 1 : i;
                long long total = 0;
                for (int k = low; k <= high; k++) total += ways[i][k];
                ways[i + 1][j] = total % MOD;
            }
        }
        long long answer = 0;
        for (long long w : ways[n]) answer = (answer + w) % MOD;
        return (int)answer;
    }
};
