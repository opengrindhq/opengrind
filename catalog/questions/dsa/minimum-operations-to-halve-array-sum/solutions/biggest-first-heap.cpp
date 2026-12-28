#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int halveArray(vector<int>& nums) {
        priority_queue<double> heap;  // the biggest number is in front
        double total = 0;
        for (int x : nums) {
            heap.push((double)x);
            total += x;
        }
        double goal = total / 2;
        double removed = 0;
        int ops = 0;
        while (removed < goal) {
            double biggest = heap.top();
            heap.pop();
            double half = biggest / 2;  // one half leaves the sum, the other goes back
            heap.push(half);
            removed += half;
            ops++;
        }
        return ops;
    }
};
