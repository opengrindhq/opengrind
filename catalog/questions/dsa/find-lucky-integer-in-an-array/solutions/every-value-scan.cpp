#include <vector>
using namespace std;

class Solution {
public:
    int findLucky(vector<int>& arr) {
        int best = -1;
        for (int x : arr) {
            if (x > best) {
                int count = 0;
                for (int y : arr) {
                    if (y == x) count++;
                }
                if (count == x) best = x;
            }
        }
        return best;
    }
};
