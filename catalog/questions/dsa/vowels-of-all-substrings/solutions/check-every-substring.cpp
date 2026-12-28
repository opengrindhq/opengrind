#include <string>
using namespace std;

class Solution {
public:
    long long countVowels(string word) {
        string vowelLetters = "aeiou";
        int n = (int)word.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            long long vowels = 0; // vowels in word[start..end]
            for (int end = start; end < n; end++) {
                if (vowelLetters.find(word[end]) != string::npos) {
                    vowels++;
                }
                total += vowels;
            }
        }
        return total;
    }
};
