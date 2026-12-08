#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumPairRemoval(vector<int>& nums) {
        int n = nums.size();
        vector<long long> values(nums.begin(), nums.end());
        vector<int> prev(n), nxt(n);
        vector<bool> alive(n, true);
        for (int i = 0; i < n; i++) {
            prev[i] = i - 1;
            nxt[i] = (i + 1 < n) ? i + 1 : -1;
        }

        int bad = 0;
        for (int i = 0; i + 1 < n; i++) {
            if (values[i] > values[i + 1]) bad++;
        }
        // Entries are (sum, left index), so ties go to the leftmost pair.
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int i = 0; i + 1 < n; i++) heap.push({values[i] + values[i + 1], i});

        int operations = 0;
        while (bad > 0) {
            pair<long long, int> top = heap.top();
            heap.pop();
            long long total = top.first;
            int i = top.second;
            int j = nxt[i];
            if (!alive[i] || j == -1 || values[i] + values[j] != total) continue;
            int p = prev[i];
            int q = nxt[j];
            if (p != -1 && values[p] > values[i]) bad--;
            if (values[i] > values[j]) bad--;
            if (q != -1 && values[j] > values[q]) bad--;
            values[i] = total;
            alive[j] = false;
            nxt[i] = q;
            if (q != -1) prev[q] = i;
            if (p != -1 && values[p] > values[i]) bad++;
            if (q != -1 && values[i] > values[q]) bad++;
            if (p != -1) heap.push({values[p] + values[i], p});
            if (q != -1) heap.push({values[i] + values[q], i});
            operations++;
        }
        return operations;
    }
};
