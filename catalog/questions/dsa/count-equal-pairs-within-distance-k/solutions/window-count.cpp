#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualPairs(vector<int>& code, int k) {
        unordered_map<int, int> counts;
        long long total = 0;
        for (int j = 0; j < (int)code.size(); j++) {
            int value = code[j];
            int gone = j - k - 1;  // the position that has just become too far back
            if (gone >= 0) {
                int old = code[gone];
                counts[old]--;
            }
            int partners = counts[value];
            total += partners;
            counts[value] = partners + 1;
        }
        return total;
    }
};
