#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> wordSubsets(vector<string>& words1, vector<string>& words2) {
        // need[c]: the most copies of letter c that any single word in words2 asks for.
        vector<int> need(26, 0);
        for (const string& b : words2) {
            vector<int> counts(26, 0);
            for (char ch : b) counts[ch - 'a']++;
            for (int c = 0; c < 26; c++) need[c] = max(need[c], counts[c]);
        }
        vector<string> out;
        for (const string& a : words1) {
            vector<int> have(26, 0);
            for (char ch : a) have[ch - 'a']++;
            bool ok = true;
            for (int c = 0; c < 26; c++) {
                if (have[c] < need[c]) {
                    ok = false;  // too few copies of letter c
                    break;
                }
            }
            if (ok) out.push_back(a);
        }
        return out;
    }
};
