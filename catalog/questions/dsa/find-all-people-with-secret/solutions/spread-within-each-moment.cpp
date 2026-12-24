#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findAllPeople(int n, vector<vector<int>>& meetings, int firstPerson) {
        vector<bool> knows(n, false);
        knows[0] = true;
        knows[firstPerson] = true;
        sort(meetings.begin(), meetings.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        size_t start = 0;
        while (start < meetings.size()) {
            int moment = meetings[start][2];
            size_t end = start;
            while (end < meetings.size() && meetings[end][2] == moment) {
                end++;
            }
            // The meetings at one moment form a graph. The secret spreads from everyone who already knows it.
            unordered_map<int, vector<int>> graph;
            for (size_t i = start; i < end; i++) {
                graph[meetings[i][0]].push_back(meetings[i][1]);
                graph[meetings[i][1]].push_back(meetings[i][0]);
            }
            vector<int> stack;
            for (auto& entry : graph) {
                if (knows[entry.first]) {
                    stack.push_back(entry.first);
                }
            }
            while (!stack.empty()) {
                int person = stack.back();
                stack.pop_back();
                for (int other : graph[person]) {
                    if (!knows[other]) {
                        knows[other] = true;
                        stack.push_back(other);
                    }
                }
            }
            start = end;
        }
        vector<int> result;
        for (int person = 0; person < n; person++) {
            if (knows[person]) {
                result.push_back(person);
            }
        }
        return result;
    }
};
