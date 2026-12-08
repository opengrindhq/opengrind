#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> twoEditWords(vector<string>& queries, vector<string>& dictionary) {
        vector<string> result;
        for (const string& word : queries) {
            for (const string& candidate : dictionary) {
                int mismatches = 0;
                for (size_t i = 0; i < word.size() && mismatches <= 2; i++) {
                    if (word[i] != candidate[i]) mismatches++;
                }
                if (mismatches <= 2) {
                    result.push_back(word);
                    break;
                }
            }
        }
        return result;
    }
};
