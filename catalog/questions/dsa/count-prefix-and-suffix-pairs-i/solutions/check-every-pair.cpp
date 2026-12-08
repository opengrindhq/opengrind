#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPrefixSuffixPairs(vector<string>& words) {
        int count = 0;
        for (size_t i = 0; i < words.size(); i++) {
            for (size_t j = i + 1; j < words.size(); j++) {
                const string& a = words[i];
                const string& b = words[j];
                if (a.size() <= b.size() && b.compare(0, a.size(), a) == 0 &&
                    b.compare(b.size() - a.size(), a.size(), a) == 0) {
                    count++;
                }
            }
        }
        return count;
    }
};
