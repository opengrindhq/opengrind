#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countVowelSubstrings(string word) {
        string vowels = "aeiou";
        int total = 0, runStart = 0;
        vector<int> lastSeen(5, -1);
        for (int end = 0; end < (int)word.size(); end++) {
            size_t v = vowels.find(word[end]);
            if (v == string::npos) {
                runStart = end + 1;
                fill(lastSeen.begin(), lastSeen.end(), -1);
                continue;
            }
            lastSeen[v] = end;
            int earliest = *min_element(lastSeen.begin(), lastSeen.end());
            if (earliest >= 0) {
                int starts = earliest - runStart + 1;
                total += starts;
            }
        }
        return total;
    }
};
