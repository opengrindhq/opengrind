#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumNumberOfStringPairs(vector<string>& words) {
        int pairs = 0;
        for (size_t i = 0; i + 1 < words.size(); i++) {
            for (size_t j = i + 1; j < words.size(); j++) {
                string reverse(words[j].rbegin(), words[j].rend());
                if (words[i] == reverse) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
};
