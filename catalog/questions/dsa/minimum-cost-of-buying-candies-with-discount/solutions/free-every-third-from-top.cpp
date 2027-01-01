#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(vector<int>& cost) {
        vector<int> ordered = cost;
        sort(ordered.begin(), ordered.end(), greater<int>());
        int total = 0;
        for (int i = 0; i < (int)ordered.size(); i++) {
            int price = ordered[i];
            int spot = i % 3;  // its place in the deal: 0 and 1 are paid for, 2 is free
            if (spot != 2) {
                total += price;
            }
        }
        return total;
    }
};
