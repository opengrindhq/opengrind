#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfPairs(vector<string>& nums, string target) {
        unordered_map<string, int> counts;
        for (const string& word : nums) counts[word]++;
        int total = 0;
        for (const string& word : nums) {
            if (target.size() > word.size() && target.compare(0, word.size(), word) == 0) {
                string rest = target.substr(word.size());
                auto found = counts.find(rest);
                if (found != counts.end()) total += found->second;
                if (rest == word) total--;
            }
        }
        return total;
    }
};
