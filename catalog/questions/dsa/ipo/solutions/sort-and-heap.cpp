#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaximizedCapital(int k, int w, vector<int>& profits, vector<int>& capital) {
        int n = (int)profits.size();
        vector<pair<int, int>> projects(n);
        for (int i = 0; i < n; i++) projects[i] = {capital[i], profits[i]};
        sort(projects.begin(), projects.end());  // least cash needed first
        priority_queue<int> affordable;  // largest profit on top
        int joined = 0;  // how many projects have joined the heap so far
        long long cash = w;
        for (int round = 0; round < k; round++) {
            while (joined < n && projects[joined].first <= cash) {
                int profit = projects[joined].second;
                affordable.push(profit);
                joined++;
            }
            if (affordable.empty()) break;
            int best = affordable.top();
            affordable.pop();
            cash += best;
        }
        return (int)cash;
    }
};
