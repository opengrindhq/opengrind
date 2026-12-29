#include <vector>
using namespace std;

class Solution {
public:
    vector<int> finishOrder(int n, vector<vector<int>>& pairs) {
        vector<vector<int>> behind(n);
        vector<int> ahead(n, 0);
        for (auto& p : pairs) {
            behind[p[0]].push_back(p[1]);
            ahead[p[1]]++;
        }
        vector<int> free;
        for (int i = 0; i < n; i++) if (ahead[i] == 0) free.push_back(i);
        bool forced = true;
        vector<int> order;
        while (!free.empty()) {
            if (free.size() > 1) forced = false;
            int racer = free.back();
            free.pop_back();
            order.push_back(racer);
            for (int later : behind[racer]) {
                if (--ahead[later] == 0) free.push_back(later);
            }
        }
        if ((int)order.size() < n) return {0, -1, -1};
        if (!forced) return {2, -1, -1};
        return {1, order.front(), order.back()};
    }
};
