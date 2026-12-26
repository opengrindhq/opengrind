#include <utility>
#include <vector>
using namespace std;

class Solution {
    // Puts each remaining piece at position i of the order in turn, then orders the rest.
    bool orders(vector<int>& arr, vector<vector<int>>& order, size_t i) {
        if (i == order.size()) {
            vector<int> joined;
            for (const vector<int>& piece : order) {
                joined.insert(joined.end(), piece.begin(), piece.end());
            }
            return joined == arr;
        }
        for (size_t j = i; j < order.size(); j++) {
            swap(order[i], order[j]);
            if (orders(arr, order, i + 1)) return true;
            swap(order[i], order[j]);
        }
        return false;
    }

public:
    bool canFormArray(vector<int>& arr, vector<vector<int>>& pieces) {
        vector<vector<int>> order = pieces;
        return orders(arr, order, 0);
    }
};
