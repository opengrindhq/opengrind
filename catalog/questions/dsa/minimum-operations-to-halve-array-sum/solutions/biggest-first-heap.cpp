#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int halveArray(vector<int>& nums) {
        priority_queue<double> heap;
        double total = 0;
        for (int x : nums) {
            heap.push((double)x);
            total += x;
        }
        double removed = 0;
        int ops = 0;
        while (removed < total / 2) {
            double biggest = heap.top();
            heap.pop();
            heap.push(biggest / 2);
            removed += biggest / 2;
            ops++;
        }
        return ops;
    }
};
