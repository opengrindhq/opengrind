#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string makeAntiPalindrome(string s) {
        int n = s.size(), m = n / 2;
        string letters = s;
        sort(letters.begin(), letters.end());
        do {
            int clash = -1;
            for (int i = 0; i < m; i++) {
                if (letters[i] == letters[n - 1 - i]) { clash = i; break; }
            }
            if (clash == -1) return letters;
        } while (next_permutation(letters.begin(), letters.end()));
        return "-1";
    }
};
