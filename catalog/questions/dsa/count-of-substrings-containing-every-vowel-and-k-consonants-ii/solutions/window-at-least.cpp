#include <string>
using namespace std;

class Solution {
public:
    long long countOfSubstrings(string word, int k) {
        long long atLeastK = atLeast(word, k);
        long long more = atLeast(word, k + 1);
        return atLeastK - more;
    }

private:
    static int vowelIndex(char c) {
        switch (c) {
            case 'a': return 0;
            case 'e': return 1;
            case 'i': return 2;
            case 'o': return 3;
            case 'u': return 4;
            default: return -1;
        }
    }

    // Substrings with all five vowels and at least `need` consonants.
    long long atLeast(const string& word, int need) {
        int counts[5] = {0, 0, 0, 0, 0};
        int missing = 5, consonants = 0, left = 0;
        long long total = 0;
        for (int right = 0; right < (int)word.size(); right++) {
            int v = vowelIndex(word[right]);
            if (v >= 0) {
                if (counts[v]++ == 0) missing--;
            } else {
                consonants++;
            }
            while (missing == 0 && consonants >= need) {
                int gone = vowelIndex(word[left]);
                left++;
                if (gone >= 0) {
                    if (--counts[gone] == 0) missing++;
                } else {
                    consonants--;
                }
            }
            total += left;  // every start before `left` works for this end
        }
        return total;
    }
};
