#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minExtraChar(string s, vector<string>& dictionary) {
        unordered_set<string> words(dictionary.begin(), dictionary.end());
        int n = s.size();
        vector<int> fewest = {0};  // fewest[i]: the fewest extra letters in the first i letters of s
        for (int i = 1; i <= n; i++) {
            int leave = fewest[i - 1] + 1;  // leave the last letter over
            fewest.push_back(leave);
            for (int start = 0; start < i; start++) {
                string piece = s.substr(start, i - start);  // or end with a word
                if (words.count(piece)) {
                    int take = fewest[start];
                    fewest[i] = min(fewest[i], take);
                }
            }
        }
        return fewest[n];
    }
};
