#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int firstUnique(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        for (int value : nums) {  // the list again, to keep its order
            int count = counts[value];
            if (count == 1) return value;
        }
        return -1;
    }
};
