#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOperations(vector<int>& target) {
        int total = 0, previous = 0;
        for (int value : target) {
            if (value > previous) {
                total += value - previous;
            }
            previous = value;
        }
        return total;
    }
};
