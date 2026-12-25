#include <string>
using namespace std;

class Solution {
public:
    string breakPalindrome(string palindrome) {
        int n = palindrome.size();
        if (n == 1) return "";
        string letters = palindrome;
        // The first letter in the first half that is not a: changing it makes the word smaller at the earliest spot.
        for (int i = 0; i < n / 2; i++) {
            if (letters[i] != 'a') {
                letters[i] = 'a';
                return letters;
            }
        }
        // Every letter in the first half is a, so the only change that works is at the end.
        letters[n - 1] = 'b';
        return letters;
    }
};
