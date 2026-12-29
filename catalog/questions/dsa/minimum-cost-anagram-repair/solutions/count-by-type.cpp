#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepairCost(string s, string t) {
        vector<int> sCount(26, 0), tCount(26, 0);
        for (char letter : s) sCount[letter - 'a']++;
        for (char letter : t) tCount[letter - 'a']++;
        // A letter both strings have costs nothing, so pair those copies first.
        vector<int> sLeft(26), tLeft(26);
        int left = 0;
        for (int i = 0; i < 26; i++) {
            int same = min(sCount[i], tCount[i]);
            sLeft[i] = sCount[i] - same;
            tLeft[i] = tCount[i] - same;
            left += sLeft[i];
        }
        int sVowels = 0, tVowels = 0;
        for (char vowel : string("aeiou")) {
            sVowels += sLeft[vowel - 'a'];
            tVowels += tLeft[vowel - 'a'];
        }
        int sConsonants = left - sVowels;
        int tConsonants = left - tVowels;
        // A vowel paired with a consonant costs 1, and it can go either way.
        int toConsonant = min(sVowels, tConsonants);
        int toVowel = min(sConsonants, tVowels);
        int crossing = toConsonant + toVowel;
        int allAtTwo = 2 * left;
        int total = allAtTwo - crossing;
        return total;
    }
};
