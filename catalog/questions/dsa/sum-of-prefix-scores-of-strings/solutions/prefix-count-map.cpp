#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumPrefixScores(vector<string>& words) {
        unordered_map<string, int> counts;
        for (const string& word : words) {
            for (int length = 1; length <= (int)word.size(); length++) {
                string prefix = word.substr(0, length);
                counts[prefix]++;
            }
        }
        vector<int> answer;
        for (const string& word : words) {
            int total = 0;
            for (int length = 1; length <= (int)word.size(); length++) {
                string prefix = word.substr(0, length);
                total += counts[prefix];
            }
            answer.push_back(total);
        }
        return answer;
    }
};
