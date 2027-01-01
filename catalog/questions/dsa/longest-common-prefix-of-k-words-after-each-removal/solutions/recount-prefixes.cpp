#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestCommonPrefix(vector<string>& words, int k) {
        vector<int> answer;
        for (size_t w = 0; w < words.size(); w++) {
            unordered_map<string, int> shared;  // each prefix, with how many of the remaining words start with it
            int longest = 0;
            for (size_t other = 0; other < words.size(); other++) {
                if (other == w) continue;
                const string& word = words[other];
                for (size_t end = 1; end <= word.size(); end++) {
                    string prefix = word.substr(0, end);
                    shared[prefix]++;
                    if (shared[prefix] >= k) longest = max(longest, (int)end);
                }
            }
            answer.push_back(longest);
        }
        return answer;
    }
};
