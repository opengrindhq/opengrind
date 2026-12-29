#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestUnbuyablePrice(int first, int second) {
        vector<int> starts(first, 0);
        for (int copies = 1; copies < first; copies++) {
            int price = copies * second;
            int row = price % first;
            starts[row] = price;
        }
        return *max_element(starts.begin(), starts.end()) - first;
    }
};
