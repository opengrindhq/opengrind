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
        auto found = heaps.find(number);
        if (found == heaps.end()) return -1;
        auto& heap = found->second;
        while (!heap.empty()) {
            int top = heap.top();
            int now = numberAt[top];
            if (now == number) return top;
            heap.pop();  // stale: this index holds something else now
        }
        return -1;
    }

private:
    unordered_map<int, int> numberAt;  // index -> the number it holds now
    // number -> min-heap of indices that held it (some may be stale)
    unordered_map<int, priority_queue<int, vector<int>, greater<int>>> heaps;
};
