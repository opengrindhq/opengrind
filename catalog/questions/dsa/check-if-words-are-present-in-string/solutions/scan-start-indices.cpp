#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> wordsPresent(string s, vector<string>& words) {
        vector<bool> result;
        for (const string& word : words) {
            bool found = false;
            for (size_t start = 0; start + word.size() <= s.size(); start++) {
                if (s.compare(start, word.size(), word) == 0) {
                    found = true;
                    break;
                }
            }
            result.push_back(found);
        }
        return result;
    }
};
