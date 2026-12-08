#include <vector>
using namespace std;

class Solution {
public:
    int maxCandies(vector<int>& status, vector<int>& candies, vector<vector<int>>& keys,
                   vector<vector<int>>& containedBoxes, vector<int>& initialBoxes) {
        int n = status.size();
        vector<bool> hasBox(n, false), hasKey(n, false), queued(n, false);
        vector<int> queue;
        for (int box : initialBoxes) {
            hasBox[box] = true;
            if (status[box] == 1 && !queued[box]) {
                queued[box] = true;
                queue.push_back(box);
            }
        }
        int total = 0;
        for (size_t head = 0; head < queue.size(); head++) {
            int box = queue[head];
            total += candies[box];
            for (int key : keys[box]) {
                hasKey[key] = true;
                if (hasBox[key] && !queued[key]) {
                    queued[key] = true;
                    queue.push_back(key);
                }
            }
            for (int inner : containedBoxes[box]) {
                hasBox[inner] = true;
                if ((status[inner] == 1 || hasKey[inner]) && !queued[inner]) {
                    queued[inner] = true;
                    queue.push_back(inner);
                }
            }
        }
        return total;
    }
};
