#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(vector<int>& target) {
        if (target.size() == 1) return target[0] == 1;
        priority_queue<long long> heap;
        long long total = 0;
        for (int value : target) {
            heap.push(value);
            total += value;
        }
        while (true) {
            long long largest = heap.top();
            heap.pop();
            long long rest = total - largest;
            if (largest == 1 || rest == 1) return true;
            if (largest <= rest || largest % rest == 0) return false;
            long long remainder = largest % rest;
            total = rest + remainder;
            heap.push(remainder);
        }
    }
};
