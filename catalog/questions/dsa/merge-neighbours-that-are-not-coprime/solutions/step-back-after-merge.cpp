#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mergeNeighbours(vector<int>& nums) {
        vector<int> items = nums;
        int i = 0;
        while (i < (int)items.size() - 1) {
            int left = items[i], right = items[i + 1];
            int shared = gcd(left, right);
            if (shared > 1) {
                int merged = left / shared * right;
                items[i] = merged;
                items.erase(items.begin() + i + 1);
                i = max(0, i - 1);
            } else {
                i++;
            }
        }
        return items;
    }
};
