#include <algorithm>
#include <stack>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& arr) {
        int n = arr.size();
        // Read the slots left side, node, right side: a search tree's values rise in this order.
        vector<int> order;
        stack<int> stack;
        int cur = 0;
        while (cur < n || !stack.empty()) {
            while (cur < n) {
                stack.push(cur);
                cur = 2 * cur + 1;
            }
            int node = stack.top();
            stack.pop();
            order.push_back(node);
            cur = 2 * node + 2;
        }
        vector<int> values(arr);
        sort(values.begin(), values.end());
        unordered_map<int, int> rank;
        for (int k = 0; k < n; k++) rank[values[k]] = k;
        // perm[i] is the slot where the value now in slot i belongs.
        vector<int> perm;
        for (int i = 0; i < n; i++) {
            int place = rank[arr[i]];
            int target = order[place];
            perm.push_back(target);
        }
        vector<bool> seen(n, false);
        int cycles = 0;
        for (int start = 0; start < n; start++) {
            if (!seen[start]) {
                cycles++;
                int nxt = start;
                while (!seen[nxt]) {
                    int slot = nxt;
                    seen[slot] = true;
                    nxt = perm[slot];
                }
            }
        }
        // A loop of k slots takes k - 1 swaps, so each loop saves one.
        return n - cycles;
    }
};
