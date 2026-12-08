#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int countDistinctKSubstrings(string s, int k) {
        unordered_map<char, int> counts;
        int total = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            counts[s[right]]++;
            if (right >= k) {
                char out = s[right - k];
                if (--counts[out] == 0) counts.erase(out);
            }
            if (right >= k - 1 && (int)counts.size() == k) total++;
        }
        return total;
    }
};
