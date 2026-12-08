#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canConvert(string a, string b, int k) {
        vector<int> countA(26, 0), countB(26, 0);
        for (char ch : a) countA[ch - 'a']++;
        for (char ch : b) countB[ch - 'a']++;
        int carry = 0;
        for (int c = 0; c < 26; c++) {
            int avail = countA[c] + carry;
            if (avail < countB[c]) return false;
            int excess = avail - countB[c];
            if (c == 25) return excess == 0;
            if (excess % k != 0) return false;
            carry = excess;
        }
        return true;
    }
};
