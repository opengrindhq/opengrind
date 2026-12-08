#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxValue(vector<int>& values, vector<int>& weights, int capacity) {
        vector<int> best(capacity + 1, 0);
        for (int room = 1; room <= capacity; room++) {
            best[room] = best[room - 1];
            for (size_t i = 0; i < values.size(); i++) {
                if (weights[i] <= room)
                    best[room] = max(best[room], best[room - weights[i]] + values[i]);
            }
        }
        return best[capacity];
    }
};
