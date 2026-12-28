#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t, vector<int>& nums) {
        const long long MOD = 1000000007LL;
        // start[c]: how many of letter c the string starts with, with a as 0 and z as 25.
        vector<long long> start(26, 0);
        for (char ch : s) start[ch - 'a']++;
        // counts[c]: the same, for the string as it is now.
        vector<long long> counts = start;
        for (int step = 1; step <= t; step++) {
            vector<long long> before = counts;
            counts.assign(26, 0);
            for (int letter = 0; letter < 26; letter++) {
                if (before[letter] == 0) continue;
                // Every copy of this letter adds one to each of its next nums[letter] letters.
                for (int k = 1; k <= nums[letter]; k++) {
                    int next = (letter + k) % 26;
                    counts[next] = (counts[next] + before[letter]) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long count : counts) total = (total + count) % MOD;
        return (int)total;
    }
};
