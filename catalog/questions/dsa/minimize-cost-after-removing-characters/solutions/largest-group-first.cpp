#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(string s, int m) {
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        long long cost = 0;
        for (int c : counts) cost += (long long) c * c;
        priority_queue<int> heap;
        for (int c : counts) if (c > 0) heap.push(c);
        for (int i = 0; i < m && !heap.empty(); i++) {
            int biggest = heap.top();
            heap.pop();
            int saving = 2 * biggest - 1;  // one letter fewer in the largest group
            cost -= saving;
            if (biggest > 1) heap.push(biggest - 1);
        }
        return cost;
    }
};
