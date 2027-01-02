#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestRepeating(string s, string queryCharacters, vector<int>& queryIndices) {
        string chars = s;
        int n = chars.size();
        vector<int> answers;
        for (size_t q = 0; q < queryIndices.size(); q++) {
            chars[queryIndices[q]] = queryCharacters[q];
            int start = 0;  // where the run being read began
            int longest = 0;
            int longestStart = 0, longestEnd = 0;
            for (int j = 0; j < n; j++) {
                if (j > 0 && chars[j] != chars[j - 1]) start = j;
                if (j - start + 1 > longest) {
                    longest = j - start + 1;
                    longestStart = start;
                    longestEnd = j;
                }
            }
            answers.push_back(longest);
        }
        return answers;
    }
};
