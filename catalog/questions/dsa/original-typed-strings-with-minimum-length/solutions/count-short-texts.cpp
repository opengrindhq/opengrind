#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int possibleStringCount(string word, int k) {
        const long long MOD = 1000000007LL;
        vector<int> runs;
        for (size_t i = 0; i < word.size();) {
            size_t j = i;
            while (j < word.size() && word[j] == word[i]) j++;
            runs.push_back((int)(j - i));
            i = j;
        }
        long long total = 1;
        for (int length : runs) total = total * length % MOD;
        int r = (int)runs.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int)total;

        // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
        int need = k - r;
        // ways[j] is how many texts of the runs so far have j extra letters.
        vector<long long> empty(need, 0);
        empty[0] = 1;
        vector<long long> ways = empty;
        for (int run = 0; run < r; run++) {
            int length = runs[run];
            vector<long long> old = ways;
            // running[i] is the sum of the first i counts of the old row.
            vector<long long> running(need + 1, 0);
            for (int i = 0; i < need; i++) running[i + 1] = running[i] + old[i];
            // This run adds 0 to `most` extra letters, so the text before it had from `low` to j.
            int most = length - 1;
            for (int j = 0; j < need; j++) {
                int low = max(0, j - most);
                long long whole = running[j + 1];
                long long cut = running[low];
                ways[j] = (whole - cut) % MOD;
            }
        }
        long long shortTexts = 0;
        for (long long count : ways) shortTexts = (shortTexts + count) % MOD;
        return (int)((total - shortTexts + MOD) % MOD);
    }
};
