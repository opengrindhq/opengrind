#include <vector>
using namespace std;

class NQueues {
    vector<int> values, next, head, tail;
    int free;
public:
    NQueues(int n, int s) : values(s, 0), next(s), head(n, -1), tail(n, -1), free(0) {
        for (int i = 0; i < s; i++) next[i] = i + 1;
        next[s - 1] = -1;
    }

    bool enqueue(int x, int m) {
        if (free == -1) return false;
        int slot = free;
        free = next[slot];
        values[slot] = x;
        next[slot] = -1;
        if (tail[m] == -1) head[m] = slot;
        else next[tail[m]] = slot;
        tail[m] = slot;
        return true;
    }

    int dequeue(int m) {
        int slot = head[m];
        if (slot == -1) return -1;
        int x = values[slot];
        head[m] = next[slot];
        if (head[m] == -1) tail[m] = -1;
        next[slot] = free;
        free = slot;
        return x;
    }
};
