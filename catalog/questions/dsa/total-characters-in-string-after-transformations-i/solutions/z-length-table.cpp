#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t) {
        const long long MOD = 1000000007LL;
        // ways[i]: how many letters one z has become after i steps.
        vector<long long> ways(t + 1, 0);
        ways[0] = 1;
        for (int i = 1; i <= t; i++) {
            if (i <= 25) {
                // The z has split into a and b, and neither has had time to split again.
                ways[i] = 2;
            } else {
                // The a is a z again after 26 steps in all, the b after 25.
                int leftA = i - 26;
                int leftB = i - 25;
                long long fromA = ways[leftA];
                long long fromB = ways[leftB];
                long long made = (fromA + fromB) % MOD;
                ways[i] = made;
            }
        }

        vector<long long> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;

        long long total = 0;
        for (int c = 0; c < 26; c++) {
            long long count = counts[c];
            if (count == 0) continue;
            char letter = (char)('a' + c);
            int stepsToZ = 'z' - letter;
            int left = t - stepsToZ;
            // A letter that never reaches z is still one letter.
            long long length = left >= 0 ? ways[left] : 1;
            long long added = count * length;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
