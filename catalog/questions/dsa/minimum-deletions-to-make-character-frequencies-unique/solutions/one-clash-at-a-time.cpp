#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    pair<int, int> findClash(const vector<int>& counts) {
        for (int lower = 0; lower < (int)counts.size(); lower++) {
            for (int keep = 0; keep < lower; keep++) {
                if (counts[lower] > 0 && counts[lower] == counts[keep]) {
                    return {keep, lower};
                }
            }
        }
        return {-1, -1};
    }

public:
    int minDeletions(string s) {
        vector<int> counts(26, 0);
        for (char c : s) {
            counts[c - 'a']++;
        }
        int deletions = 0;
        while (true) {
            int lower = findClash(counts).second;
            if (lower == -1) {
                break;
            }
            counts[lower]--;
            deletions++;
        }
        return deletions;
    }
};
