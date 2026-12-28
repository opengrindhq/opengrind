#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countTexts(string pressedKeys) {
        const long long MOD = 1000000007LL;
        int n = pressedKeys.size();
        long long answer = 1;
        int i = 0;
        while (i < n) {
            // One run of the same key. Runs of different keys never share a letter, so their counts multiply.
            int j = i;
            while (j < n && pressedKeys[j] == pressedKeys[i]) j++;
            char key = pressedKeys[i];
            int longest = (key == '7' || key == '9') ? 4 : 3;
            int run = j - i;
            // ways[t]: the ways to spell the first t presses of this run as whole letters.
            vector<long long> ways(run + 1, 0);
            ways[0] = 1;
            for (int t = 1; t <= run; t++) {
                int reach = min(longest, t);  // the most presses the last letter can take
                long long count = 0;
                for (int length = 1; length <= reach; length++) {
                    count += ways[t - length];
                }
                ways[t] = count % MOD;
            }
            answer = answer * ways[run] % MOD;
            i = j;
        }
        return (int)answer;
    }
};
