#include <string>
using namespace std;

class Solution {
public:
    int countOfSubstrings(string word, int k) {
        const string vowels = "aeiou";
        int total = 0;
        int n = (int)word.size();
        for (int start = 0; start < n; start++) {
            int mask = 0;
            int consonants = 0;
            int found = 0;
            for (int end = start; end < n; end++) {
                size_t p = vowels.find(word[end]);
                if (p != string::npos) {
                    mask |= 1 << p;
                } else {
                    consonants++;
                    if (consonants > k) {
                        break; // every longer substring holds these consonants too
                    }
                }
                if (consonants == k && mask == 31) {
                    found++;
                }
            }
            total += found;
        }
        return total;
    }
};
