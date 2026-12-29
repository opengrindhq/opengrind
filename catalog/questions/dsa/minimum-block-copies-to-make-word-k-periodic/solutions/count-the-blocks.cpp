#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minBlockCopiesToMakeKPeriodic(string word, int k) {
        unordered_map<string, int> counts;
        for (int i = 0; i < (int)word.size(); i += k) {
            string block = word.substr(i, k);
            int count = counts[block] + 1;
            counts[block] = count;
        }
        // Keep the blocks that hold the most common text. Every other block is overwritten once.
        int most = 0;
        for (const auto& entry : counts) most = max(most, entry.second);
        int total = (int)word.size() / k;
        return total - most;
    }
};
