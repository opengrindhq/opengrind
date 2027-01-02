#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getLongestSubsequence(vector<string>& words, vector<int>& groups) {
        vector<string> picked = {words[0]};
        for (size_t i = 1; i < words.size(); i++) {
            int previous = groups[i - 1];
            int current = groups[i];
            if (current != previous) picked.push_back(words[i]);
        }
        return picked;
    }
};
