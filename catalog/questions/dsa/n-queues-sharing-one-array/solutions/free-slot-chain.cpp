#include <vector>
using namespace std;

class NQueues {
    vector<int> values, nxt, head, tail;
    int freeSlot;
public:
    NQueues(int n, int s) : values(s, 0), nxt(s), head(n, -1), tail(n, -1), freeSlot(0) {
        for (int i = 0; i < s; i++) nxt[i] = i + 1;
        nxt[s - 1] = -1;
    }

    bool enqueue(int x, int m) {
        if (freeSlot == -1) return false;
        int slot = freeSlot;
        freeSlot = nxt[slot];
        values[slot] = x;
        nxt[slot] = -1;
        if (tail[m] == -1) head[m] = slot;
        else nxt[tail[m]] = slot;
        tail[m] = slot;
        return true;
    }

    int dequeue(int m) {
        int slot = head[m];
        if (slot == -1) return -1;
        int x = values[slot];
        head[m] = nxt[slot];
        if (head[m] == -1) tail[m] = -1;
        nxt[slot] = freeSlot;
        freeSlot = slot;
        return x;
    }
};
