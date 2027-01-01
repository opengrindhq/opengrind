#include <string>
using namespace std;

class Solution {
public:
    int findGoodStrings(int n, string s1, string s2, string evil) {
        const long long MOD = 1000000007LL;
        long long good = 0;
        string word = s1;
        while (true) {
            size_t at = word.find(evil);
            if (at == string::npos) good++;
            if (word >= s2) break;
            // The next string in order: raise the last letter that isn't z, and turn every z after it into a.
            int last = n - 1;
            while (word[last] == 'z') {
                word[last] = 'a';
                last--;
            }
            word[last]++;
        }
        return (int)(good % MOD);
    }
};
