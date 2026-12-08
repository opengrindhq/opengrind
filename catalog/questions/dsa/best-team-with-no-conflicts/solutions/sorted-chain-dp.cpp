#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int bestTeamScore(vector<int>& scores, vector<int>& ages) {
        int n = scores.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (ages[a] != ages[b]) return ages[a] < ages[b];
            return scores[a] < scores[b];
        });
        vector<int> best(n, 0);
        int answer = 0;
        for (int p = 0; p < n; p++) {
            int i = order[p];
            int top = 0;
            for (int q = 0; q < p; q++) {
                int j = order[q];
                if (scores[j] <= scores[i]) top = max(top, best[q]);
            }
            best[p] = scores[i] + top;
            answer = max(answer, best[p]);
        }
        return answer;
    }
};
