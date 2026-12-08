#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestSubsequenceRepeatedK(string s, int k) {
        int counts[26] = {0};
        for (char ch : s) counts[ch - 'a']++;
        string letters;
        for (int c = 0; c < 26; c++) {
            if (counts[c] >= k) letters.push_back(static_cast<char>('a' + c));
        }
        string best;
        vector<string> level = {""};
        while (!level.empty()) {
            vector<string> survivors;
            for (const string& seq : level) {
                for (char ch : letters) {
                    string cand = seq + ch;
                    if (repeats(s, cand, k)) survivors.push_back(cand);
                }
            }
            for (const string& cand : survivors) {
                if (cand.size() > best.size() || (cand.size() == best.size() && cand > best)) best = cand;
            }
            level = survivors;
        }
        return best;
    }

private:
    static bool repeats(const string& s, const string& seq, int k) {
        size_t pos = 0;
        for (int r = 0; r < k; r++) {
            for (char ch : seq) {
                pos = s.find(ch, pos);
                if (pos == string::npos) return false;
                pos++;
            }
        }
        return true;
    }
};
