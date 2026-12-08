#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int minBlockCopiesToMakeKPeriodic(string word, int k) {
        unordered_map<string, int> counts;
        for (int i = 0; i < (int)word.size(); i += k) {
            counts[word.substr(i, k)]++;
        }
        int most = 0;
        for (const auto& entry : counts) most = max(most, entry.second);
        return (int)word.size() / k - most;
    }
};
