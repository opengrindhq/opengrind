#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumPrefixScores(vector<string>& words) {
        vector<int> answer;
        for (const string& word : words) {
            int total = 0;
            for (int length = 1; length <= (int)word.size(); length++) {
                string prefix = word.substr(0, length);
                vector<int> matches;
                for (int i = 0; i < (int)words.size(); i++) {
                    if (words[i].compare(0, length, prefix) == 0) {
                        matches.push_back(i);
                    }
                }
                int score = (int)matches.size();
                total += score;
            }
            answer.push_back(total);
        }
        return answer;
    }
};
