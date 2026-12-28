#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPrefixSuffixPairs(vector<string>& words) {
        long long total = 0;
        for (size_t i = 0; i + 1 < words.size(); i++) {
            for (size_t j = i + 1; j < words.size(); j++) {
                const string& earlier = words[i];
                const string& later = words[j];
                // Where the earlier word would begin if it ended the later one. Below 0, it doesn't fit.
                int tail = (int)later.size() - (int)earlier.size();
                if (tail < 0) continue;
                bool starts = later.compare(0, earlier.size(), earlier) == 0;
                bool ends = later.compare(tail, earlier.size(), earlier) == 0;
                if (starts && ends) total++;
            }
        }
        return total;
    }
};
