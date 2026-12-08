#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaximizedCapital(int k, int w, vector<int>& profits, vector<int>& capital) {
        int n = (int)profits.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return capital[a] < capital[b]; });
        priority_queue<int> affordable;
        long long cash = w;
        int next = 0;
        for (int round = 0; round < k; round++) {
            while (next < n && capital[order[next]] <= cash) {
                affordable.push(profits[order[next]]);
                next++;
            }
            if (affordable.empty()) break;
            cash += affordable.top();
            affordable.pop();
        }
        return (int)cash;
    }
};
