#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stableMountains(vector<int>& height, int threshold) {
        vector<int> stable;
        for (int i = 1; i < (int)height.size(); i++) {
            int front = i - 1;
            if (height[front] > threshold) stable.push_back(i);
        }
        return stable;
    }
};
