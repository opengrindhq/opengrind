#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& arrays, int k) {
        // Each entry is (value, array index, position in that array).
        using Entry = tuple<int, int, int>;
        priority_queue<Entry, vector<Entry>, greater<Entry>> heap;
        for (int i = 0; i < (int)arrays.size(); i++) {
            heap.push(make_tuple(arrays[i][0], i, 0));
        }
        int value = 0;
        for (int step = 0; step < k; step++) {
            auto top = heap.top();
            heap.pop();
            value = get<0>(top);
            int arrayIndex = get<1>(top), pos = get<2>(top);
            if (pos + 1 < (int)arrays[arrayIndex].size()) {
                heap.push(make_tuple(arrays[arrayIndex][pos + 1], arrayIndex, pos + 1));
            }
        }
        return value;
    }
};
