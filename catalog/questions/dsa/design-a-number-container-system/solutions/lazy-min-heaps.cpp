#include <functional>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class NumberContainers {
public:
    NumberContainers() {}

    void change(int index, int number) {
        numberAt[index] = number;
        heaps[number].push(index);
    }

    int find(int number) {
        priority_queue<int, vector<int>, greater<int>>& heap = heaps[number];
        // An index filled with something else is stale; drop it when it reaches the top.
        while (!heap.empty() && numberAt[heap.top()] != number) heap.pop();
        return heap.empty() ? -1 : heap.top();
    }

private:
    unordered_map<int, int> numberAt;
    unordered_map<int, priority_queue<int, vector<int>, greater<int>>> heaps;
};
