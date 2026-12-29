#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minBlockCopiesToMakeKPeriodic(string word, int k) {
        vector<string> blocks;
        for (int i = 0; i < (int)word.size(); i += k) {
            blocks.push_back(word.substr(i, k));
        }
        int best = (int)blocks.size();
        for (const string& target : blocks) {
            // One copy for each block that does not hold the target text yet.
            int cost = 0;
            for (const string& block : blocks) {
                if (block != target) cost++;
            }
            best = min(best, cost);
        }
        return best;
    }
};
