#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestCommonPrefix(vector<string>& strs) {
        const string& first = strs[0];
        for (size_t i = 0; i < first.size(); i++) {
            char letter = first[i];
            for (size_t row = 0; row < strs.size(); row++) {
                const string& word = strs[row];
                // This word has ended, or it has another letter here: no longer answer can work.
                if (i >= word.size() || word[i] != letter) {
                    return first.substr(0, i);
                }
            }
        }
        return first;
    }
};
