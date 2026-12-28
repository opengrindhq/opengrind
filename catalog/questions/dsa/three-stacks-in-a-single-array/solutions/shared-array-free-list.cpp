#include <vector>
using namespace std;

class Solution {
public:
    vector<int> threeStacks(vector<int>& stack, vector<int>& value) {
        int n = stack.size();
        vector<int> arr(n, 0), nxt(n);
        // nxt[slot] is the slot below it in its stack or, when the slot is free, the next free slot.
        for (int slot = 0; slot < n; slot++) nxt[slot] = slot + 1;
        if (n > 0) nxt[n - 1] = -1;
        vector<int> top(3, -1), out;
        int free = 0;
        for (int i = 0; i < n; i++) {
            int s = stack[i];
            int v = value[i];
            if (v == -1) {
                if (top[s] == -1) {
                    out.push_back(-1);
                } else {
                    int slot = top[s];
                    out.push_back(arr[slot]);
                    top[s] = nxt[slot];
                    nxt[slot] = free;
                    free = slot;
                }
            } else {
                int slot = free;
                free = nxt[slot];
                arr[slot] = v;
                nxt[slot] = top[s];
                top[s] = slot;
            }
        }
        return out;
    }
};
