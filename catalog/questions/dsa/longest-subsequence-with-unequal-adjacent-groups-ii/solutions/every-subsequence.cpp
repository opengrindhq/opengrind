#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getWordsInLongestSubsequence(vector<string>& words, vector<int>& groups) {
        int n = words.size();
        vector<int> longest;
        // Each bit of mask says whether that word is picked.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    picked.push_back(i);
                }
            }
            bool valid = true;
            for (size_t k = 1; k < picked.size(); k++) {
                int a = picked[k - 1], b = picked[k];
                if (groups[a] == groups[b] || !oneLetterApart(words[a], words[b])) {
                    valid = false;
                    break;
                }
            }
            if (valid && picked.size() > longest.size()) {
                longest = picked;
            }
        }
        vector<string> answer;
        for (int i : longest) {
            answer.push_back(words[i]);
        }
        return answer;
    }

private:
    static bool oneLetterApart(const string& a, const string& b) {
        if (a.size() != b.size()) return false;
        int diff = 0;
        for (size_t k = 0; k < a.size(); k++) {
            if (a[k] != b[k]) {
                diff++;
                if (diff > 1) return false;
            }
        }
        return diff == 1;
    }
};
