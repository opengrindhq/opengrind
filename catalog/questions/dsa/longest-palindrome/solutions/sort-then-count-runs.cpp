#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestPalindrome(string s) {
        string letters = s;
        sort(letters.begin(), letters.end());
        int n = letters.size();
        int total = 0;
        bool hasOdd = false;
        int i = 0;
        while (i < n) {
            char letter = letters[i];
            int j = i;
            while (j < n && letters[j] == letter) j++;
            int count = j - i;
            int spare = count % 2;  // 1 when one copy is left without a partner
            int used = count - spare;
            total += used;
            if (spare == 1) hasOdd = true;
            i = j;
        }
        return hasOdd ? total + 1 : total;
    }
};
