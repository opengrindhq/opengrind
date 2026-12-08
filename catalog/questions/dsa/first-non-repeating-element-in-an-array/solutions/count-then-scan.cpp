#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int firstUnique(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) counts[x]++;
        for (int x : nums) {
            if (counts[x] == 1) return x;
        }
        return -1;
    }
};
