#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(string s, int m) {
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        priority_queue<int> heap;
        for (int c : counts) if (c > 0) heap.push(c);
        for (int i = 0; i < m && !heap.empty(); i++) {
            int biggest = heap.top();
            heap.pop();
            if (biggest > 1) heap.push(biggest - 1);
        }
        long long total = 0;
        while (!heap.empty()) {
            long long c = heap.top();
            total += c * c;
            heap.pop();
        }
        return total;
    }
};
