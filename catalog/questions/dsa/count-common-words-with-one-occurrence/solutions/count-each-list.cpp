#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countWords(vector<string>& words1, vector<string>& words2) {
        unordered_map<string, int> count1, count2;
        for (const string& w : words1) {
            count1[w]++;
        }
        for (const string& w : words2) {
            count2[w]++;
        }
        int total = 0;
        for (const auto& entry : count1) {
            if (entry.second == 1 && count2[entry.first] == 1) {
                total++;
            }
        }
        return total;
    }
};
