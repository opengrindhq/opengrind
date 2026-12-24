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
            // Everyone already placed is at least as tall, so the count is exactly the index.
            queue.insert(queue.begin() + ahead, {height, ahead});
        }
        return queue;
    }
};
