#include <climits>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructBstInorder(vector<int>& levelOrder) {
        int n = levelOrder.size();
        vector<int> left(n, -1), right(n, -1);
        // A slot is a place where a node may go: its parent, its side (0 left, 1 right), and the range (low, high), both ends left out.
        struct Slot { int parent, side; long long low, high; };
        deque<Slot> slots;
        slots.push_back({-1, 0, LLONG_MIN, LLONG_MAX});
        int root = -1;
        for (int i = 0; i < n; i++) {
            long long v = levelOrder[i];
            Slot s;
            do {
                s = slots.front();
                slots.pop_front();
            } while (!(s.low < v && v < s.high));
            if (s.parent == -1) root = i;
            else if (s.side == 0) left[s.parent] = i;
            else right[s.parent] = i;
            slots.push_back({i, 0, s.low, v});
            slots.push_back({i, 1, v, s.high});
        }
        vector<int> out;
        vector<int> stack;
        int cur = root;
        while (!stack.empty() || cur != -1) {
            while (cur != -1) {
                stack.push_back(cur);
                cur = left[cur];
            }
            cur = stack.back();
            stack.pop_back();
            out.push_back(levelOrder[cur]);
            cur = right[cur];
        }
        return out;
    }
};
