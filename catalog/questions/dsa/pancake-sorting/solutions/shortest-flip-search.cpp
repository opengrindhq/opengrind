#include <algorithm>
#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pancakeSort(vector<int>& arr) {
        // One character for each plate: the numbers are at most 100, so each fits.
        string start(arr.begin(), arr.end());
        string target = start;
        sort(target.begin(), target.end());
        // Breadth-first search over every arrangement the flips can reach, so the first route found is the shortest.
        unordered_map<string, pair<string, int>> parent;
        parent[start] = {"", 0};
        queue<string> waiting;
        waiting.push(start);
        while (!waiting.empty()) {
            string state = waiting.front();
            waiting.pop();
            for (int k = 2; k <= (int)state.size(); k++) {
                string nxt = state;
                reverse(nxt.begin(), nxt.begin() + k);
                if (parent.count(nxt)) continue;
                parent[nxt] = {state, k};
                if (nxt == target) {
                    vector<int> flips;
                    string cur = nxt;
                    while (cur != start) {
                        flips.push_back(parent[cur].second);
                        cur = parent[cur].first;
                    }
                    reverse(flips.begin(), flips.end());
                    return flips;
                }
                waiting.push(nxt);
            }
        }
        return {};
    }
};
