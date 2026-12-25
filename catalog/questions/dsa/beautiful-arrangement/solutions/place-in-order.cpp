#include <vector>
using namespace std;

class Solution {
    vector<bool> used;

    int place(int n, int pos) {
        if (pos > n) return 1;
        int total = 0;
        for (int v = 1; v <= n; v++) {
            if (!used[v] && (v % pos == 0 || pos % v == 0)) {
                used[v] = true;
                total += place(n, pos + 1);
                used[v] = false;
            }
        }
        return total;
    }

public:
    int countArrangement(int n) {
        used.assign(n + 1, false);
        return place(n, 1);
    }
};
