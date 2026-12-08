#include <vector>
using namespace std;

class Solution {
public:
    vector<int> threeStacks(vector<int>& stack, vector<int>& value) {
        int n = stack.size();
        vector<int> arr(n, 0), nxt(n);
        for (int i = 0; i < n; i++) nxt[i] = i + 1;
        if (n > 0) nxt[n - 1] = -1;
        vector<int> top(3, -1), out;
        int freeHead = 0;
        for (int q = 0; q < n; q++) {
            int s = stack[q];
            if (value[q] == -1) {
                if (top[s] == -1) {
                    out.push_back(-1);
                } else {
                    int i = top[s];
                    out.push_back(arr[i]);
                    top[s] = nxt[i];
                    nxt[i] = freeHead;
                    freeHead = i;
                }
            } else {
                int i = freeHead;
                freeHead = nxt[i];
                arr[i] = value[q];
                nxt[i] = top[s];
                top[s] = i;
            }
        }
        return out;
    }
};
