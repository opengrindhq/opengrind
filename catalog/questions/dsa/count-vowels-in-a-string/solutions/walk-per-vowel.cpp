#include <string>
using namespace std;

class Solution {
public:
    int countVowels(string s) {
        const string vowels = "aeiouAEIOU";
        int count = 0;
        for (char vowel : vowels) {
            for (char ch : s) {
                if (ch == vowel) count++;
            }
        }
        return count;
    }
};
