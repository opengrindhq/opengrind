#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool reportSpam(vector<string>& message, vector<string>& bannedWords) {
        unordered_set<string> banned(bannedWords.begin(), bannedWords.end());
        int hits = 0;
        for (const string& word : message) {
            if (banned.count(word)) {
                hits++;
                if (hits == 2) {
                    return true;
                }
            }
        }
        return false;
    }
};
