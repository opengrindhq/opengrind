#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructDistancedSequence(int n) {
        int size = 2 * n - 1;
        vector<int> seq(size, 0);
        vector<bool> used(n + 1, false);
        place(0, n, seq, used);
        return seq;
    }

private:
    // Fill from pos onward; true once every position is filled.
    bool place(int pos, int n, vector<int>& seq, vector<bool>& used) {
        int size = seq.size();
        if (pos == size) return true;
        if (seq[pos] != 0) return place(pos + 1, n, seq, used);
        for (int v = n; v >= 1; v--) {
            if (used[v]) continue;
            if (v == 1) {
                seq[pos] = 1;
                used[1] = true;
                if (place(pos + 1, n, seq, used)) return true;
                seq[pos] = 0;
                used[1] = false;
            } else {
                int second = pos + v;
                if (second < size && seq[second] == 0) {
                    seq[pos] = v;
                    seq[second] = v;
                    used[v] = true;
                    if (place(pos + 1, n, seq, used)) return true;
                    seq[pos] = 0;
                    seq[second] = 0;
                    used[v] = false;
                }
            }
        }
        return false;
    }
};
