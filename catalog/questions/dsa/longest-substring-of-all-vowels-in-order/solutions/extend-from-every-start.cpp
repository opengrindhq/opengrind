#include <set>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBeautifulSubstring(string word) {
        int n = word.size(), best = 0;
        for (int start = 0; start < n; start++) {
            set<char> found;
            for (int end = start; end < n; end++) {
                if (end > start && word[end] < word[end - 1]) break;  // the letters went backwards
                found.insert(word[end]);
                int length = end - start + 1;
                if (found.size() == 5) best = max(best, length);
            }
        }
        return best;
    }
};
