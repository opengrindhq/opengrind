#include <string>
using namespace std;

class Solution {
public:
    string customSortString(string order, string s) {
        bool inOrder[26] = {false};
        for (char ch : order) inOrder[ch - 'a'] = true;
        int counts[26] = {0};
        for (char ch : s) counts[ch - 'a']++;
        string out;
        for (char ch : order) {
            string block(counts[ch - 'a'], ch);  // empty when s has no copy of ch
            out += block;
        }
        // The last block holds every letter that order never mentions.
        string block;
        for (char ch : s) {
            if (!inOrder[ch - 'a']) block += ch;
        }
        out += block;
        return out;
    }
};
