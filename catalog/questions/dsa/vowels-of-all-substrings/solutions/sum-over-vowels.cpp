#include <string>
using namespace std;

class Solution {
public:
    long long countVowels(string word) {
        long long n = (long long)word.size();
        long long total = 0;
        for (long long i = 0; i < n; i++) {
            char c = word[i];
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u') {
                total += (i + 1) * (n - i);
            }
        }
        return total;
    }
};
