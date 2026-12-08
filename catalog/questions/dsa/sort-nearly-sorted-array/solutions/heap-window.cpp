#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortNearlySorted(vector<int>& arr, int k) {
        priority_queue<int, vector<int>, greater<int>> heap(arr.begin(), arr.begin() + k + 1);
        vector<int> out;
        out.reserve(arr.size());
        for (size_t i = k + 1; i < arr.size(); i++) {
            out.push_back(heap.top());
            heap.pop();
            heap.push(arr[i]);
        }
        while (!heap.empty()) {
            out.push_back(heap.top());
            heap.pop();
        }
        return out;
    }
};
