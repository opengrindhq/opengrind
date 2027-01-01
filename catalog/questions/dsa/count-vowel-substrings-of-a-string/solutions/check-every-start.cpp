#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int countVowelSubstrings(string word) {
        string vowels = "aeiou";
        int total = 0;
        int n = (int)word.size();
        for (int start = 0; start < n; start++) {
            unordered_set<char> seen;
            int found = 0;
            int end = start;
            while (end < n && vowels.find(word[end]) != string::npos) {
                seen.insert(word[end]);
                if (seen.size() == 5) {
                    found++;
                }
                end++;
            }
            total += found;
        }
        return total;
    }
};
