#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPrefixSuffixPairs(vector<string>& words) {
        int count = 0;
        for (size_t i = 0; i < words.size(); i++) {
            for (size_t j = i + 1; j < words.size(); j++) {
                const string& earlier = words[i];
                const string& later = words[j];
                // A longer word can't fit at either end of a shorter one.
                bool fits = earlier.size() <= later.size();
                bool starts = fits && later.compare(0, earlier.size(), earlier) == 0;
                bool ends = fits && later.compare(later.size() - earlier.size(), earlier.size(), earlier) == 0;
                if (starts && ends) count++;
            }
        }
        return count;
    }
};
