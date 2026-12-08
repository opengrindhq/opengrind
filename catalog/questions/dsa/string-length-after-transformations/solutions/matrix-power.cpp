#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t, vector<int>& nums) {
        const long long MOD = 1000000007LL;
        typedef vector<vector<long long>> Matrix;
        // step[c][d]: how many letters d one letter c turns into in a single transformation.
        Matrix power(26, vector<long long>(26, 0));
        for (int c = 0; c < 26; c++) {
            for (int k = 1; k <= nums[c]; k++) power[c][(c + k) % 26] += 1;
        }
        // counts[d]: how many letters d the string has now. Apply the step t times by squaring it.
        vector<long long> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        long long e = t;
        while (e > 0) {
            if (e & 1) {
                vector<long long> next(26, 0);
                for (int c = 0; c < 26; c++) {
                    for (int d = 0; d < 26; d++) next[d] = (next[d] + counts[c] * power[c][d]) % MOD;
                }
                counts = next;
            }
            Matrix squared(26, vector<long long>(26, 0));
            for (int i = 0; i < 26; i++) {
                for (int k = 0; k < 26; k++) {
                    for (int j = 0; j < 26; j++) squared[i][j] = (squared[i][j] + power[i][k] * power[k][j]) % MOD;
                }
            }
            power = squared;
            e >>= 1;
        }
        long long total = 0;
        for (long long x : counts) total = (total + x) % MOD;
        return (int)total;
    }
};
