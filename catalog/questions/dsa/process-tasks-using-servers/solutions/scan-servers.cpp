#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignTasks(vector<int>& servers, vector<int>& tasks) {
        vector<long long> freeAt(servers.size(), 0);  // the second each server is free again
        vector<int> answers;
        for (int j = 0; j < (int)tasks.size(); j++) {
            // The arrival, or the first finish if every server is busy.
            long long start = max((long long)j, *min_element(freeAt.begin(), freeAt.end()));
            int server = -1;
            for (int i = 0; i < (int)servers.size(); i++) {
                // Free by then, and strictly lighter, so a tie keeps the lower index.
                if (freeAt[i] <= start && (server == -1 || servers[i] < servers[server])) server = i;
            }
            long long finish = start + tasks[j];
            freeAt[server] = finish;
            answers.push_back(server);
        }
        return answers;
    }
};
