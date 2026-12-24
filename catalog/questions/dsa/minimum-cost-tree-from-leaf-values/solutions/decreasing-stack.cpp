#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int mctFromLeafValues(vector<int>& arr) {
        // The leaves still waiting to be used up, largest at the bottom. The bottom entry is larger than any leaf.
        vector<int> stack = {INT_MAX};
        int total = 0;
        for (int leaf : arr) {
            while (stack.back() <= leaf) {
                // small is no larger than the leaf on either side of it, so it is used up now.
                int small = stack.back();
                stack.pop_back();
                int partner = min(stack.back(), leaf);
                int cost = small * partner;
                total += cost;
            }
            stack.push_back(leaf);
        }
        // What is left falls from bottom to top, so the top one's only neighbour is the one under it.
        while (stack.size() > 2) {
            int small = stack.back();
            stack.pop_back();
            int partner = stack.back();
            int cost = small * partner;
            total += cost;
        }
        return total;
    }
};
