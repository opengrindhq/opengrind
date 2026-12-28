#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t, vector<int>& nums) {
        const long long MOD = 1000000007LL;
        typedef vector<vector<long long>> Table;
        // counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
        vector<long long> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        // table[c][d]: how many letters d one letter c turns into after `size` transformations.
        Table table(26, vector<long long>(26, 0));
        for (int c = 0; c < 26; c++) {
            for (int k = 1; k <= nums[c]; k++) table[c][(c + k) % 26] = 1;
        }
        for (int bit = 0; (1LL << bit) <= t; bit++) {
            long long size = 1LL << bit;
            if (bit > 0) {
                // Twice as many transformations: half of them, then the other half.
                Table half = table;
                table.assign(26, vector<long long>(26, 0));
                for (int c = 0; c < 26; c++) {
                    for (int mid = 0; mid < 26; mid++) {
                        for (int d = 0; d < 26; d++) table[c][d] = (table[c][d] + half[c][mid] * half[mid][d]) % MOD;
                    }
                }
            }
            long long needed = t & size;
            if (needed) {
                vector<long long> before = counts;
                counts.assign(26, 0);
                for (int letter = 0; letter < 26; letter++) {
                    long long many = before[letter];
                    for (int d = 0; d < 26; d++) counts[d] = (counts[d] + many * table[letter][d]) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long count : counts) total = (total + count) % MOD;
        return (int)total;
    }
};
