#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxBoxes(vector<int>& boxes, vector<int>& warehouse) {
        vector<int> caps;
        int low = warehouse[0];
        for (int height : warehouse) {
            low = min(low, height);
            caps.push_back(low);
        }
        sort(caps.begin(), caps.end());
        vector<int> sortedBoxes = boxes;
        sort(sortedBoxes.begin(), sortedBoxes.end());
        int placed = 0;
        for (int cap : caps) {
            if (placed < (int)sortedBoxes.size()) {
                int box = sortedBoxes[placed];  // the smallest box left
                if (box <= cap) {
                    placed++;
                }
            }
        }
        return placed;
    }
};
