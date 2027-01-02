#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestSubsequenceRepeatedK(string s, int k) {
        int counts[26] = {0};
        for (char ch : s) counts[ch - 'a']++;
        // Only letters that appear at least k times can be part of an answer.
        string letters;
        for (int c = 0; c < 26; c++) {
            if (counts[c] >= k) letters.push_back(static_cast<char>('a' + c));
        }
        string best;
        vector<string> level = {""};
        // An answer of this length uses length * k letters of s.
        int longest = static_cast<int>(s.size()) / k;
        for (int length = 1; length <= longest; length++) {
            vector<string> longer;
            for (const string& seq : level) {
                for (char ch : letters) {
                    string cand = seq + ch;
                    longer.push_back(cand);
                    string wanted;
                    for (int r = 0; r < k; r++) wanted += cand;
                    bool fits = isSubsequence(wanted, s);
                    if (fits && (cand.size() > best.size() || cand > best)) best = cand;
                }
            }
            level = longer;
        }
        return best;
    }

private:
    // Whether the letters of wanted are all in s, in order. Each one is looked for only after the one before it.
    static bool isSubsequence(const string& wanted, const string& s) {
        size_t found = 0;
        for (char ch : s) {
            if (found < wanted.size() && ch == wanted[found]) found++;
        }
        return found == wanted.size();
    }
};
