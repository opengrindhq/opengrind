#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> reconstructQueue(vector<vector<int>>& people) {
        // Tallest first. Among equals, the smaller count first.
        vector<vector<int>> order = people;
        sort(order.begin(), order.end(), [](const vector<int>& x, const vector<int>& y) {
            if (x[0] != y[0]) return x[0] > y[0];
            return x[1] < y[1];
        });
        vector<vector<int>> queue;
        for (const auto& person : order) {
            int height = person[0], ahead = person[1];
            // Try each slot from the front, and count from scratch the people it would put in front.
            for (int slot = 0; slot <= (int)queue.size(); slot++) {
                int count = 0;
                for (int i = 0; i < slot; i++) {
                    if (queue[i][0] >= height) count++;
                }
                if (count == ahead) {
                    queue.insert(queue.begin() + slot, {height, ahead});
                    break;
                }
            }
        }
        return queue;
    }
};
