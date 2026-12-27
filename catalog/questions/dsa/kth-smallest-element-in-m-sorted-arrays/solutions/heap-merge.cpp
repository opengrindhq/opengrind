#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& arrays, int k) {
        // The front of an array is its first value not taken yet: (value, array, position).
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
            int i = get<1>(top), j = get<2>(top);
            if (j + 1 < (int)arrays[i].size()) {
                int following = arrays[i][j + 1];
                heap.push(make_tuple(following, i, j + 1));
            }
        }
        return value;
    }
};
