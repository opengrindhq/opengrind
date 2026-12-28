#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int eatenApples(vector<int>& apples, vector<int>& days) {
        // Min-heap of {rot day, apples left in that batch}: the batch that rots soonest is on top.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        int n = apples.size();
        int eaten = 0;
        int day = 0;
        while (day < n || !heap.empty()) {
            if (day < n && apples[day] > 0) heap.push({day + days[day], apples[day]});
            while (!heap.empty() && heap.top().first <= day) heap.pop();
            if (!heap.empty()) {
                int rot = heap.top().first;
                int left = heap.top().second - 1;
                heap.pop();
                eaten++;
                if (left > 0) heap.push({rot, left});
            }
            day++;
        }
        return eaten;
    }
};
