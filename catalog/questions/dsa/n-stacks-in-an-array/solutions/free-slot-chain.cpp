#include <vector>
using namespace std;

class NStacks {
public:
    NStacks(int n, int s) : values(s), nxt(s), top(n, -1), freeHead(0) {
        for (int i = 0; i < s; i++) nxt[i] = i + 1 < s ? i + 1 : -1;
    }
    bool push(int x, int m) {
        if (freeHead == -1) return false;
        int slot = freeHead;
        freeHead = nxt[slot];
        values[slot] = x;
        nxt[slot] = top[m];
        top[m] = slot;
        return true;
    }
    int pop(int m) {
        int slot = top[m];
        if (slot == -1) return -1;
        top[m] = nxt[slot];
        nxt[slot] = freeHead;
        freeHead = slot;
        return values[slot];
    }
private:
    vector<int> values, nxt, top;
    int freeHead;
};
