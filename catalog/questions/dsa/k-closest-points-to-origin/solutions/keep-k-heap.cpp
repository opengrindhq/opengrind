#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> kClosest(vector<vector<int>>& points, int k) {
        // Max-heap of (squared distance, index): the farthest kept point is on top.
        priority_queue<pair<int, int>> heap;
        for (int i = 0; i < (int)points.size(); i++) {
            int d = points[i][0] * points[i][0] + points[i][1] * points[i][1];
            heap.push({d, i});
            if ((int)heap.size() > k) {
                heap.pop();
            }
        }
        vector<vector<int>> answer;
        while (!heap.empty()) {
            answer.push_back(points[heap.top().second]);
            heap.pop();
        }
        return answer;
    }
};
