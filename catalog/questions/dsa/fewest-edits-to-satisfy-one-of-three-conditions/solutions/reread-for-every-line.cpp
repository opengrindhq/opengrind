#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCharacters(string a, string b) {
        int lenA = a.size(), lenB = b.size();
        int best = lenA + lenB;
        // Third rule: both strings become the same single letter.
        for (char letter = 'a'; letter <= 'z'; letter++) {
            int changes = 0;
            for (char ch : a) if (ch != letter) changes++;
            for (char ch : b) if (ch != letter) changes++;
            best = min(best, changes);
        }
        // First two rules: draw a line after one letter, then read both strings against it.
        for (char letter = 'a'; letter < 'z'; letter++) {
            vector<int> aboveA, belowB;
            for (int i = 0; i < lenA; i++) if (a[i] > letter) aboveA.push_back(i);
            for (int i = 0; i < lenB; i++) if (b[i] <= letter) belowB.push_back(i);
            // Each character is on the wrong side for exactly one of the two orders.
            int bFirst = (lenA - (int)aboveA.size()) + (lenB - (int)belowB.size());
            int aFirst = aboveA.size() + belowB.size();
            best = min(best, min(aFirst, bFirst));
            // Every character is at or before the line, so later lines cost the same.
            if (aboveA.empty() && (int)belowB.size() == lenB) break;
        }
        return best;
    }
};
