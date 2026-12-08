#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int secondSmallest(vector<int>& nums) {
        int first = INT_MAX, second = INT_MAX;
        for (int x : nums) {
            if (x < first) {
                second = first;
                first = x;
            } else if (x < second) {
                second = x;
            }
        }
        return second;
    }
};
