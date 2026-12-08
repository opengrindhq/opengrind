#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int countCompleteSubstrings(string word, int k) {
        int n = word.size();
        long long total = 0;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end < n && abs(word[end] - word[end - 1]) <= 2) {
                continue;
            }
            // word[start, end) is one piece.
            bool seen[26] = {false};
            int distinct = 0;
            for (int i = start; i < end; i++) {
                if (!seen[word[i] - 'a']) {
                    seen[word[i] - 'a'] = true;
                    distinct++;
                }
            }
            int length = end - start;
            for (int m = 1; m <= min(distinct, length / k); m++) {
                int size = m * k;
                int count[26] = {0};
                int good = 0;
                for (int r = start; r < end; r++) {
                    int c = word[r] - 'a';
                    count[c]++;
                    if (count[c] == k) {
                        good++;
                    } else if (count[c] == k + 1) {
                        good--;
                    }
                    if (r - start >= size) {
                        int d = word[r - size] - 'a';
                        if (count[d] == k) {
                            good--;
                        } else if (count[d] == k + 1) {
                            good++;
                        }
                        count[d]--;
                    }
                    if (r - start >= size - 1 && good == m) {
                        total++;
                    }
                }
            }
            start = end;
        }
        return (int)total;
    }
};
