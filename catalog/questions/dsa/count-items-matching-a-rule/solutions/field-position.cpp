#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countMatches(vector<vector<string>>& items, string ruleKey, string ruleValue) {
        int field = ruleKey == "type" ? 0 : (ruleKey == "color" ? 1 : 2);
        int count = 0;
        for (const vector<string>& item : items) {
            if (item[field] == ruleValue) {
                count++;
            }
        }
        return count;
    }
};
