#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numMatchingSubseq(string s, vector<string>& words) {
        int count = 0;
        for (const string& word : words) {
            int matched = 0;
            for (char ch : s) {
                char needed = matched < (int)word.size() ? word[matched] : '\0';  // '\0' once the word is complete
                if (ch == needed) {
                    matched++;
                }
            }
            if (matched == (int)word.size()) {
                count++;
            }
        }
        return count;
    }
};
