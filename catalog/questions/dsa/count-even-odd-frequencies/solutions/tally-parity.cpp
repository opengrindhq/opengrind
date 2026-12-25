#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countEvenOddFrequencies(vector<int>& arr) {
        unordered_map<int, int> tallies;
        for (int value : arr) {
            int tally = tallies[value] + 1;
            tallies[value] = tally;
        }
        int odd = 0;
        for (auto& entry : tallies) {
            int tally = entry.second;
            if (tally % 2 == 1) odd++;
        }
        return {odd, (int)tallies.size() - odd}; // every tally that isn't odd is even
    }
};
