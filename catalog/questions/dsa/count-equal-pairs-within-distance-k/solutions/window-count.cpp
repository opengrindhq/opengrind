#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualPairs(vector<int>& code, int k) {
        unordered_map<int, int> counts;
        long long total = 0;
        for (int j = 0; j < (int)code.size(); j++) {
            if (j - k - 1 >= 0) {
                counts[code[j - k - 1]]--;
            }
            total += counts[code[j]];
            counts[code[j]]++;
        }
        return total;
    }
};
