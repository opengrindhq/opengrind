#include <vector>
using namespace std;

class Solution {
public:
    long long countCompleteDayPairs(vector<int>& hours) {
        vector<long long> count(24, 0);  // how many earlier hours had each remainder when divided by 24
        long long pairs = 0;
        for (int h : hours) {
            int r = h % 24;
            pairs += count[(24 - r) % 24];
            count[r]++;
        }
        return pairs;
    }
};
