#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSuitableSweets(vector<int>& sweet, vector<int>& expiry, vector<vector<int>>& queries) {
        int n = sweet.size();
        vector<int> expirySorted = expiry;
        sort(expirySorted.begin(), expirySorted.end());
        vector<int> bySweet(n);
        for (int i = 0; i < n; i++) bySweet[i] = i;
        sort(bySweet.begin(), bySweet.end(), [&](int a, int b) { return sweet[a] > sweet[b]; });
        int q = queries.size();
        vector<int> queryOrder(q);
        for (int j = 0; j < q; j++) queryOrder[j] = j;
        sort(queryOrder.begin(), queryOrder.end(), [&](int a, int b) { return queries[a][0] > queries[b][0]; });
        vector<int> tree(n + 1, 0), answers(q, 0);
        int added = 0, p = 0;
        for (int j : queryOrder) {
            int x = queries[j][0], y = queries[j][1];
            while (p < n && sweet[bySweet[p]] >= x) {
                int i = lower_bound(expirySorted.begin(), expirySorted.end(), expiry[bySweet[p]]) - expirySorted.begin() + 1;
                for (; i <= n; i += i & -i) tree[i]++;
                added++;
                p++;
            }
            int upTo = upper_bound(expirySorted.begin(), expirySorted.end(), y) - expirySorted.begin();
            int atOrBelow = 0;
            for (int i = upTo; i > 0; i -= i & -i) atOrBelow += tree[i];
            answers[j] = added - atOrBelow;
        }
        return answers;
    }
};
