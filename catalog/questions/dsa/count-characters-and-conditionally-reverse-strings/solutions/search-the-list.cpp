#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reverseOddCounts(vector<string>& words, vector<char>& chars) {
        vector<string> result;
        for (string word : words) {
            int count = 0;
            for (char letter : word) {
                bool found = false;
                for (size_t i = 0; i < chars.size(); i++) {
                    if (chars[i] == letter) {
                        found = true;
                        break;
                    }
                }
                if (found) count++;
            }
            if (count % 2 == 1) reverse(word.begin(), word.end());
            result.push_back(word);
        }
        return result;
    }
};
