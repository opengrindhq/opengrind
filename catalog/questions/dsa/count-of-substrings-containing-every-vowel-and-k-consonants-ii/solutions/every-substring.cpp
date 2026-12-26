#include <string>
using namespace std;

class Solution {
public:
    long long countOfSubstrings(string word, int k) {
        const string vowels = "aeiou";
        int n = (int)word.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            bool seen[5] = {false, false, false, false, false};
            int distinct = 0, consonants = 0;
            int found = 0;  // substrings from this start that count
            for (int end = start; end < n; end++) {
                size_t v = vowels.find(word[end]);
                if (v == string::npos) {
                    consonants++;
                } else if (!seen[v]) {
                    seen[v] = true;
                    distinct++;
                }
                if (consonants > k) break;
                if (consonants == k && distinct == 5) found++;
            }
            total += found;
        }
        return total;
    }
};
