#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int countCompleteSubstrings(string word, int k) {
        int n = word.size();
        int total = 0;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end < n) {
                int gap = abs(word[end] - word[end - 1]);
                if (gap <= 2) {
                    continue;
                }
            }
            // word[start, end) is one piece: no neighbours in it are more than two apart.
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
                // A window of m * k letters is complete when m letters appear exactly k times each.
                int size = m * k;
                int count[26] = {0};
                int good = 0;  // letters that appear exactly k times in the window
                for (int right = start; right < end; right++) {
                    int joins = word[right] - 'a';
                    count[joins]++;
                    if (count[joins] == k) {
                        good++;
                    } else if (count[joins] == k + 1) {
                        good--;
                    }
                    int left = max(start, right - size + 1);
                    if (left > start) {
                        int leaves = word[left - 1] - 'a';
                        if (count[leaves] == k) {
                            good--;
                        } else if (count[leaves] == k + 1) {
                            good++;
                        }
                        count[leaves]--;
                    }
                    int width = right - left + 1;
                    if (width == size && good == m) {
                        total++;
                    }
                }
            }
            start = end;
        }
        return total;
    }
};
