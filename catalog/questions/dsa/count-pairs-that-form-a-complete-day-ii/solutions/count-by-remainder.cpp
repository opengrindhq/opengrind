#include <vector>
using namespace std;

class Solution {
public:
    long long countCompleteDayPairs(vector<int>& hours) {
        vector<long long> counts(24, 0);  // counts[r]: earlier tasks that are r hours past a whole day
        long long pairs = 0;
        for (int length : hours) {
            int leftover = length % 24;
            int partner = (24 - leftover) % 24;  // the last % 24 turns 24 into 0
            long long found = counts[partner];
            pairs += found;
            counts[leftover]++;  // after the lookup, so a task never pairs with itself
        }
        return pairs;
    }
};
