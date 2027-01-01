#include <vector>
using namespace std;

class Solution {
public:
    bool equalSideHeights(vector<int>& values) {
        if (values[0] == -1) return true;
        int n = values.size();
        vector<int> left(n, -1);
        vector<int> right(n, -1);
        vector<int> order = {0};
        size_t head = 0;
        int nxt = 1;
        while (head < order.size()) {
            int node = order[head++];
            int leftEntry = nxt;
            int rightEntry = nxt + 1;
            nxt += 2;
            if (values[leftEntry] != -1) { left[node] = leftEntry; order.push_back(leftEntry); }
            if (values[rightEntry] != -1) { right[node] = rightEntry; order.push_back(rightEntry); }
        }

        vector<int> heights;
        for (int start : {left[0], right[0]}) {
            int count = 0;
            vector<int> below;
            if (start != -1) below.push_back(start);
            while (!below.empty()) {
                vector<int> layer = below;
                count++;
                below.clear();
                for (int x : layer) {
                    if (left[x] != -1) below.push_back(left[x]);
                    if (right[x] != -1) below.push_back(right[x]);
                }
            }
            heights.push_back(count);
        }
        return heights[0] == heights[1];
    }
};
