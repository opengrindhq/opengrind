#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string longestCommonPrefix(vector<string>& strs) {
        string prefix = strs[0];
        for (size_t row = 1; row < strs.size(); row++) {
            const string& word = strs[row];
            // Cut one letter at a time until this word starts with the candidate.
            while (word.compare(0, prefix.size(), prefix) != 0) {
                prefix.pop_back();
            }
        }
        return prefix;
    }
};
