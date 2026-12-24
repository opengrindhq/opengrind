#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindrome(string s) {
        vector<int> counts(128, 0);
        for (char ch : s) counts[(unsigned char)ch]++;
        int total = 0;
        bool hasOdd = false;
        for (int letter = 0; letter < 128; letter++) {
            int count = counts[letter];
            int spare = count % 2;  // 1 when one copy is left without a partner
            int used = count - spare;
            total += used;
            if (spare == 1) hasOdd = true;
        }
        return hasOdd ? total + 1 : total;
    }
};
