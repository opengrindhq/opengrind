#include <vector>
using namespace std;

class Solution {
public:
    int maxShipments(vector<int>& weight) {
        vector<int> stack;  // positions that can still be the nearest heavier one; the lightest is on top
        int lastEnd = -1;   // where the last taken shipment ends
        int count = 0;
        for (int r = 0; r < (int)weight.size(); r++) {
            int w = weight[r];
            while (!stack.empty() && weight[stack.back()] <= w) stack.pop_back();
            int start = stack.empty() ? -1 : stack.back();  // the nearest heavier position before r
            if (start > lastEnd) {
                count++;
                lastEnd = r;
            }
            stack.push_back(r);
        }
        return count;
    }
};
