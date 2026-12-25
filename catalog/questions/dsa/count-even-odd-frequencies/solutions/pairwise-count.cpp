#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countEvenOddFrequencies(vector<int>& arr) {
        int odd = 0;
        int even = 0;
        unordered_set<int> seen;
        for (int value : arr) {
            if (seen.count(value)) continue; // counted already: each value counts once
            seen.insert(value);
            int tally = 0;
            for (int x : arr) {
                if (x == value) tally++;
            }
            if (tally % 2 == 1) odd++;
            else even++;
        }
        return {odd, even};
    }
};
