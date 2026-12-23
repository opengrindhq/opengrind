#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortNearlySorted(vector<int>& arr, int k) {
        // Every value that could belong in slot 0.
        priority_queue<int, vector<int>, greater<int>> heap(arr.begin(), arr.begin() + k + 1);
        vector<int> out;
        out.reserve(arr.size());
        for (size_t i = k + 1; i < arr.size(); i++) {
            // arr[i] and everything after it is more than k places from the slot being filled.
            int smallest = heap.top();
            heap.pop();
            out.push_back(smallest);
            heap.push(arr[i]);  // now the next slot's candidates are all in
        }
        while (!heap.empty()) {
            int smallest = heap.top();
            heap.pop();
            out.push_back(smallest);
        }
        return out;
    }
};
