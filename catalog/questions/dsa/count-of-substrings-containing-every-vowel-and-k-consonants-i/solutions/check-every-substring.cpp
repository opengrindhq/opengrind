#include <string>
using namespace std;

class Solution {
public:
    int countOfSubstrings(string word, int k) {
        const string vowels = "aeiou";
        int total = 0;
        int n = (int)word.size();
        for (int start = 0; start < n; start++) {
            int found = 0;
            for (int end = start; end < n; end++) {
                // Read this substring from its first letter.
                int mask = 0;
                int consonants = 0;
                for (int i = start; i <= end; i++) {
                    size_t p = vowels.find(word[i]);
                    if (p != string::npos) {
                        mask |= 1 << p;
                    } else {
                        consonants++;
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
