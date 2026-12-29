#include <vector>
using namespace std;

class Solution {
public:
    vector<int> powerGridMaintenance(int c, vector<vector<int>>& connections, vector<vector<int>>& queries) {
        vector<int> parent(c + 1);
        for (int i = 0; i <= c; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto& e : connections) {
            int ra = find(e[0]), rb = find(e[1]);
            if (ra != rb) parent[ra] = rb;
        }
        vector<vector<int>> members(c + 1);
        for (int s = 1; s <= c; s++) {
            int root = find(s);
            members[root].push_back(s);
        }
        vector<int> ptr(c + 1, 0);
        vector<bool> online(c + 1, true);
        vector<int> out;
        for (auto& q : queries) {
            int t = q[0], x = q[1];
            if (t == 2) {
                online[x] = false;
                continue;
            }
            if (online[x]) {
                out.push_back(x);
                continue;
            }
            int r = find(x);
            auto& group = members[r];
            while (ptr[r] < (int)group.size() && !online[group[ptr[r]]]) ptr[r]++;
            int answer = ptr[r] < (int)group.size() ? group[ptr[r]] : -1;
            out.push_back(answer);
        }
        return out;
    }
};
