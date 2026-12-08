#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRevenue(vector<int>& vacantSeats, int fans) {
        priority_queue<int> heap;
        for (int seats : vacantSeats) {
            if (seats > 0) heap.push(seats);
        }
        long long total = 0;
        for (int i = 0; i < fans; i++) {
            int seats = heap.top();
            heap.pop();
            total += seats;
            if (seats > 1) heap.push(seats - 1);
        }
        return (int)total;
    }
};
