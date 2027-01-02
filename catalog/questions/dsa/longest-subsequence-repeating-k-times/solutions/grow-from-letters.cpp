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
        while (!level.empty()) {
            // A string that repeats k times has a prefix that does too, so only survivors get extended.
            vector<string> survivors;
            for (const string& seq : level) {
                for (char ch : letters) {
                    string cand = seq + ch;
                    string wanted;
                    for (int r = 0; r < k; r++) wanted += cand;
                    vector<int> spots = earliestSpots(s, wanted);
                    bool fits = spots.size() == wanted.size();
                    if (fits) survivors.push_back(cand);
                }
            }
            for (const string& kept : survivors) {
                if (kept.size() > best.size() || (kept.size() == best.size() && kept > best)) best = kept;
            }
            level = survivors;
        }
        return best;
    }

private:
    // Where each letter of wanted is found in s, always the earliest one left. Stops at the first letter not found.
    static vector<int> earliestSpots(const string& s, const string& wanted) {
        vector<int> spots;
        int spot = -1;
        for (char ch : wanted) {
            spot = static_cast<int>(s.find(ch, spot + 1));
            if (spot < 0) break;
            spots.push_back(spot);
        }
        return spots;
    }
};
