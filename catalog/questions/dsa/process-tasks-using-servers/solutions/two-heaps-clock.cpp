#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignTasks(vector<int>& servers, vector<int>& tasks) {
        // Free servers by (weight, index); busy servers by (second they are free again, index).
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> freeServers;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> busy;
        for (int i = 0; i < (int)servers.size(); i++) freeServers.push({servers[i], i});
        vector<int> answers;
        long long now = 0;
        for (int j = 0; j < (int)tasks.size(); j++) {
            now = max(now, (long long)j);  // the task arrives at second j, or later if it waited
            if (freeServers.empty()) now = max(now, busy.top().first);
            while (!busy.empty() && busy.top().first <= now) {
                int i = busy.top().second;
                busy.pop();
                freeServers.push({servers[i], i});
            }
            int server = freeServers.top().second;
            freeServers.pop();
            answers.push_back(server);
            busy.push({now + tasks[j], server});
        }
        return answers;
    }
};
