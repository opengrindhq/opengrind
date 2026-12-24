#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool closeStrings(string word1, string word2) {
        vector<int> count1 = countLetters(word1);
        vector<int> count2 = countLetters(word2);
        bool sameLetters = true;
        for (int i = 0; i < 26; i++) {
            if ((count1[i] == 0) != (count2[i] == 0)) sameLetters = false;
        }
        if (!sameLetters) return false;  // no move brings in a letter the word doesn't have
        // An exchange trades counts between letters, so which letter owns a count doesn't matter.
        vector<int> sorted1 = count1, sorted2 = count2;
        sort(sorted1.begin(), sorted1.end());
        sort(sorted2.begin(), sorted2.end());
        bool sameCounts = sorted1 == sorted2;
        return sameCounts;
    }

private:
    vector<int> countLetters(const string& word) {
        vector<int> count(26, 0);  // one slot for each letter, a to z
        for (char letter : word) count[letter - 'a']++;
        return count;
    }
};
