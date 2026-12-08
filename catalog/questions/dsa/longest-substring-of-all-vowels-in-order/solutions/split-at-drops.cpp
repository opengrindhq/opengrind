#include <set>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBeautifulSubstring(string word) {
        int n = word.size(), best = 0, start = 0;
        for (int end = 1; end <= n; end++) {
            if (end == n || word[end] < word[end - 1]) {
                set<char> letters(word.begin() + start, word.begin() + end);
                if (letters.size() == 5) best = max(best, end - start);
                start = end;
            }
        }
        return best;
    }
};
