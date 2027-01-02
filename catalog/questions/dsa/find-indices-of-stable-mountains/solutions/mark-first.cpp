#include <vector>
using namespace std;

class Solution {
public:
    vector<int> stableMountains(vector<int>& height, int threshold) {
        vector<bool> tall;
        for (int h : height) tall.push_back(h > threshold);
        vector<int> stable;
        for (int i = 1; i < (int)height.size(); i++) {
            int front = i - 1;
            if (tall[front]) stable.push_back(i);
        }
        return stable;
    }
};
