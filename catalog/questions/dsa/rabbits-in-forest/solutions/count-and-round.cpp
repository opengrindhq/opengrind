#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int numRabbits(vector<int>& answers) {
        map<int, int> counts;
        for (int a : answers) counts[a]++;
        int total = 0;
        for (auto& entry : counts) {
            int size = entry.first + 1;
            int c = entry.second;
            int groups = (c + size - 1) / size;
            total += groups * size;
        }
        return total;
    }
};
