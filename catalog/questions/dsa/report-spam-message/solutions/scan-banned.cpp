#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool reportSpam(vector<string>& message, vector<string>& bannedWords) {
        int hits = 0;
        for (const string& word : message) {
            for (const string& banned : bannedWords) {
                if (word == banned) {
                    hits++;
                    break;
                }
            }
            if (hits == 2) {
                return true;
            }
        }
        return false;
    }
};
