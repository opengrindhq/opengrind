#include <vector>
using namespace std;

class Solution {
public:
    int countGreater(vector<int>& counts, int k) {
        int total = 0;
        for (int c : counts) {
            if (c > k) total++;
        }
        return total;
    }
};
