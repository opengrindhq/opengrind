#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialNodes(vector<int>& encoding) {
        vector<int> values{encoding[0]};
        vector<vector<int>> children(1);
        vector<int> queue{0};
        int pos = 1;
        for (size_t head = 0; head < queue.size(); head++) {
            int node = queue[head];
            int k = encoding[pos++];
            for (int j = 0; j < k; j++) {
                values.push_back(encoding[pos++]);
                children.push_back({});
                int child = (int)values.size() - 1;
                children[node].push_back(child);
                queue.push_back(child);
            }
        }
        int count = 0;
        unordered_set<int> path;
        vector<int> stack{0};
        while (!stack.empty()) {
            int item = stack.back();
            stack.pop_back();
            if (item < 0) {
                int node = ~item;
                path.erase(values[node]);
                continue;
            }
            int v = values[item];
            if (path.count(v)) continue;
            path.insert(v);
            count++;
            stack.push_back(~item);
            for (int c : children[item]) stack.push_back(c);
        }
        return count;
    }
};
