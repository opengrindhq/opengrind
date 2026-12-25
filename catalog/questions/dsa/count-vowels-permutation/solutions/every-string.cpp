#include <string>
using namespace std;

class Solution {
public:
    int countVowelPermutation(int n) {
        const long long MOD = 1000000007LL;
        const string vowels = "aeiou";
        string word(n, 'a');
        long long count = 0;
        for (char first : vowels) {
            word[0] = first;
            count += countRest(word, 1, vowels);
        }
        long long total = count % MOD;
        return (int)total;
    }

private:
    // Fills every place from k on in every way, and counts the full strings that keep the rules.
    long long countRest(string& word, int k, const string& vowels) {
        if (k == (int)word.size()) return isAllowed(word) ? 1 : 0;
        long long count = 0;
        for (char letter : vowels) {
            word[k] = letter;
            count += countRest(word, k + 1, vowels);
        }
        return count;
    }

    bool isAllowed(const string& word) {
        for (int k = 0; k + 1 < (int)word.size(); k++) {
            if (allowedNext(word[k]).find(word[k + 1]) == string::npos) return false;
        }
        return true;
    }

    const string& allowedNext(char letter) {
        static const string afterA = "e", afterE = "ai", afterI = "aeou", afterO = "iu", afterU = "a";
        switch (letter) {
            case 'a': return afterA;
            case 'e': return afterE;
            case 'i': return afterI;
            case 'o': return afterO;
            default: return afterU;
        }
    }
};
