#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxPriorityQueuePops(vector<int>& kinds, vector<int>& values) {
        vector<int> heap;
        vector<int> out;
        for (size_t op = 0; op < kinds.size(); op++) {
            if (kinds[op] == 1) {
                heap.push_back(values[op]);
                size_t i = heap.size() - 1;
                while (i > 0) {
                    size_t parent = (i - 1) / 2;
                    if (heap[parent] >= heap[i]) break;
                    swap(heap[parent], heap[i]);
                    i = parent;
                }
            } else if (heap.empty()) {
                out.push_back(-1);
            } else {
                out.push_back(heap[0]);
                int last = heap.back();
                heap[0] = last;
                heap.pop_back();
                size_t i = 0, n = heap.size();
                while (true) {
                    size_t left = 2 * i + 1, right = left + 1, big = i;
                    if (left < n && heap[left] > heap[big]) big = left;
                    if (right < n && heap[right] > heap[big]) big = right;
                    if (big == i) break;
                    swap(heap[big], heap[i]);
                    i = big;
                }
            }
        }
        return out;
    }
};
