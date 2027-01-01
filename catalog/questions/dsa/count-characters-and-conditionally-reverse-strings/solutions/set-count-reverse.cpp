#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reverseOddCounts(vector<string>& words, vector<char>& chars) {
        unordered_set<char> wanted(chars.begin(), chars.end());
        vector<string> result;
        for (string word : words) {
            int count = 0;
            for (char letter : word) {
                bool found = wanted.count(letter) > 0;
                if (found) count++;
            }
            if (count % 2 == 1) reverse(word.begin(), word.end());
            result.push_back(word);
        }
        return result;
    }
};
