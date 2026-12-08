#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteDayPairs(vector<int>& hours) {
        vector<int> seen(24, 0);
        int pairs = 0;
        for (int h : hours) {
            int leftover = h % 24;
            pairs += seen[(24 - leftover) % 24];
            seen[leftover]++;
        }
        return pairs;
    }
};
