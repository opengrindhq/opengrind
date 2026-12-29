#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int possibleStringCount(string word, int k) {
        const long long MOD = 1000000007LL;
        // Each run may have been typed with 1 letter, 2 letters, and so on up to all it shows.
        vector<string> texts = {""};
        for (size_t i = 0; i < word.size();) {
            size_t j = i;
            while (j < word.size() && word[j] == word[i]) j++;
            size_t length = j - i;
            vector<string> longer;
            for (const string& start : texts) {
                for (size_t kept = 1; kept <= length; kept++) longer.push_back(start + string(kept, word[i]));
            }
            texts = longer;
            i = j;
        }
        long long count = 0;
        for (const string& text : texts) {
            int letters = (int)text.size();
            if (letters >= k) count++;
        }
        return (int)(count % MOD);
    }
};
