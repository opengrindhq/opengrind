#include <set>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBeautifulSubstring(string word) {
        int n = word.size(), best = 0, start = 0;
        for (int end = 1; end <= n; end++) {
            char before = word[end - 1];
            if (end == n || word[end] < before) {
                // The letters from start to end - 1 never go backwards, so only the five vowels are left to check.
                int length = end - start;
                int vowels = set<char>(word.begin() + start, word.begin() + end).size();
                if (vowels == 5) best = max(best, length);
                start = end;
            }
        }
        return best;
    }
};
