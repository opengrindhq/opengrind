#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) counts[value]++;
        int total = 0;
        for (auto& entry : counts) {
            int count = entry.second;
            if (count == 1) return -1;
            // A third of the copies, rounded up: triples, and pairs for what is left over.
            int moves = (count + 2) / 3;
            total += moves;
        }
        return total;
    }
};
