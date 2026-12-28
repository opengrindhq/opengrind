#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> friendRequests(int n, vector<vector<int>>& restrictions, vector<vector<int>>& requests) {
        vector<int> group(n);
        for (int i = 0; i < n; i++) group[i] = i;  // everyone starts alone, labelled with their own number
        vector<bool> answer;
        for (auto& req : requests) {
            int gu = group[req[0]], gv = group[req[1]];
            if (gu == gv) {  // already linked: nothing new
                answer.push_back(true);
                continue;
            }
            bool ok = true;
            for (auto& res : restrictions) {
                int gx = group[res[0]], gy = group[res[1]];
                if ((gx == gu && gy == gv) || (gx == gv && gy == gu)) {
                    ok = false;  // one person in each group
                    break;
                }
            }
            answer.push_back(ok);
            if (ok) {
                for (int p = 0; p < n; p++) {
                    if (group[p] == gv) group[p] = gu;  // the whole group moves
                }
            }
        }
        return answer;
    }
};
