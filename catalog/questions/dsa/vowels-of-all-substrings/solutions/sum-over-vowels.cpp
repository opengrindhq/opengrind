#include <string>
using namespace std;

class Solution {
public:
    long long countVowels(string word) {
        string vowelLetters = "aeiou";
        long long n = (long long)word.size();
        long long total = 0;
        for (long long i = 0; i < n; i++) {
            char letter = word[i];
            if (vowelLetters.find(letter) != string::npos) {
                long long starts = i + 1; // a substring holding this vowel starts at 0..i
                long long ends = n - i;   // and ends at i..n-1
                long long share = starts * ends;
                total += share;
            }
        }
        return total;
    }
};
