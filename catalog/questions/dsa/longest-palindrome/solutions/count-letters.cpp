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
        for (int count : counts) {
            total += count - count % 2;
            if (count % 2 == 1) hasOdd = true;
        }
        return hasOdd ? total + 1 : total;
    }
};
