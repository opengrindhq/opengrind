#include <vector>
using namespace std;

class NStacks {
public:
    NStacks(int n, int s) : values(s), next(s), top(n, -1), free(0) {
        for (int i = 0; i < s; i++) next[i] = i + 1 < s ? i + 1 : -1;
    }
    bool push(int x, int m) {
        if (free == -1) return false;
        int slot = free;
        free = next[slot];
        values[slot] = x;
        next[slot] = top[m];
        top[m] = slot;
        return true;
    }
    int pop(int m) {
        int slot = top[m];
        if (slot == -1) return -1;
        top[m] = next[slot];
        next[slot] = free;
        free = slot;
        return values[slot];
    }
private:
    vector<int> values, next, top;
    int free;
};
