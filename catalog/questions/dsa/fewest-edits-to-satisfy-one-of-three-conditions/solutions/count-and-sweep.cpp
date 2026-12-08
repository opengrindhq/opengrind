#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCharacters(string a, string b) {
        vector<int> countA(26, 0), countB(26, 0);
        for (char ch : a) countA[ch - 'a']++;
        for (char ch : b) countB[ch - 'a']++;
        int lenA = a.size(), lenB = b.size();
        int best = lenA + lenB;
        for (int x = 0; x < 26; x++) {
            best = min(best, (lenA - countA[x]) + (lenB - countB[x]));
        }
        int atOrBelowA = 0, atOrBelowB = 0;
        for (int c = 0; c < 25; c++) {
            atOrBelowA += countA[c];
            atOrBelowB += countB[c];
            best = min(best, (lenA - atOrBelowA) + atOrBelowB);
            best = min(best, (lenB - atOrBelowB) + atOrBelowA);
        }
        return best;
    }
};
