#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfPairs(vector<string>& nums, string target) {
        unordered_map<string, int> counts;
        for (const string& text : nums) counts[text]++;
        int total = 0;
        for (const string& word : nums) {
            if (target.size() > word.size() && target.compare(0, word.size(), word) == 0) {
                string rest = target.substr(word.size());
                auto found = counts.find(rest);
                int copies = found == counts.end() ? 0 : found->second;
                int partners = copies;
                if (rest == word) partners--;  // a position cannot pair with itself
                total += partners;
            }
        }
        return total;
    }
};
