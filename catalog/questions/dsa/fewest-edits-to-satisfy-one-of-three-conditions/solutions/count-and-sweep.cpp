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
            int aboveA = lenA - atOrBelowA, aboveB = lenB - atOrBelowB;
            int bFirst = aboveB + atOrBelowA;
            int aFirst = aboveA + atOrBelowB;
            best = min(best, min(aFirst, bFirst));
            // Every character is at or before the line, so later lines cost the same.
            if (aboveA == 0 && aboveB == 0) break;
        }
        return best;
    }
};
