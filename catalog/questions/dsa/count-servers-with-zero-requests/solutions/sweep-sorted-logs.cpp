#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countServers(int n, vector<vector<int>>& logs, int x, vector<int>& queries) {
        vector<vector<int>> byTime(logs);
        sort(byTime.begin(), byTime.end(), [](const vector<int>& a, const vector<int>& b) { return a[1] < b[1]; });
        int count = queries.size();
        vector<int> order(count);
        for (int i = 0; i < count; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return queries[a] < queries[b]; });
        vector<int> hits(n + 1, 0);  // requests from each server inside the current window
        int active = 0;              // servers with at least one request inside the window
        int added = 0, removed = 0;
        vector<int> answer(count, 0);
        for (int i : order) {
            int q = queries[i];
            int start = q - x;
            while (added < (int)byTime.size() && byTime[added][1] <= q) {
                int server = byTime[added][0];
                if (hits[server] == 0) active++;
                hits[server]++;
                added++;
            }
            while (removed < added && byTime[removed][1] < start) {
                int server = byTime[removed][0];
                hits[server]--;
                if (hits[server] == 0) active--;
                removed++;
            }
            answer[i] = n - active;
        }
        return answer;
    }
};
