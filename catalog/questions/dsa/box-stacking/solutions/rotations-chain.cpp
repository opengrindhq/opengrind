#include <algorithm>
#include <array>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int tallestStack(vector<int>& height, vector<int>& width, vector<int>& length) {
        vector<array<int, 3>> items;
        for (size_t i = 0; i < height.size(); i++) {
            array<int, 3> d = {height[i], width[i], length[i]};
            sort(d.begin(), d.end());
            items.push_back({d[0], d[1], d[2]});
            items.push_back({d[0], d[2], d[1]});
            items.push_back({d[1], d[2], d[0]});
        }
        sort(items.begin(), items.end(), greater<array<int, 3>>());
        int m = items.size();
        vector<long long> best(m, 0);
        long long ans = 0;
        for (int i = 0; i < m; i++) {
            long long under = 0;
            for (int j = 0; j < i; j++) {
                // Item j can hold item i only if both of its base sides are strictly larger.
                if (items[j][0] > items[i][0] && items[j][1] > items[i][1])
                    under = max(under, best[j]);
            }
            best[i] = under + items[i][2];
            ans = max(ans, best[i]);
        }
        return (int)ans;
    }
};
