#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countServers(int n, vector<vector<int>>& logs, int x, vector<int>& queries) {
        vector<int> answer;
        for (int q : queries) {
            int start = q - x;
            unordered_set<int> busy;  // servers with at least one request inside the window
            for (const vector<int>& log : logs) {
                int server = log[0], time = log[1];
                if (start <= time && time <= q) busy.insert(server);
            }
            answer.push_back(n - (int)busy.size());
        }
        return answer;
    }
};
