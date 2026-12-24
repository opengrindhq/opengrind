#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numRabbits(vector<int>& answers) {
        unordered_map<int, int> counts;
        for (int reply : answers) {
            int times = counts[reply] + 1;
            counts[reply] = times;
        }
        int total = 0;
        for (auto& entry : counts) {
            int a = entry.first;
            int count = entry.second;
            int size = a + 1;  // the rabbit itself and its a others
            int groups = (count + size - 1) / size;  // rounded up
            int rabbits = groups * size;
            total += rabbits;
        }
        return total;
    }
};
