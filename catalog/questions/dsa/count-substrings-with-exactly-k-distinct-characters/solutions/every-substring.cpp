#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    long long countKDistinct(string s, int k) {
        int n = s.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            unordered_set<char> seen;
            int found = 0;  // substrings from this start with exactly k different letters
            for (int end = start; end < n; end++) {
                seen.insert(s[end]);
                if ((int)seen.size() > k) break;  // every longer one holds these letters too
                if ((int)seen.size() == k) found++;
            }
            total += found;
        }
        return total;
    }
};
