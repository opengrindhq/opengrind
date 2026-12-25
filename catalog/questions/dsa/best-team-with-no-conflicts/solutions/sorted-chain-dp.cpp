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
        for (int pos = 0; pos < n; pos++) {
            int i = order[pos];
            int score = scores[i];
            int top = 0;
            for (int prev = 0; prev < pos; prev++) {
                int j = order[prev];
                // The last player so far has the highest score, so not falling below it means no clash at all.
                if (scores[j] <= score) top = max(top, best[prev]);
            }
            best[pos] = score + top;
            answer = max(answer, best[pos]);
        }
        return answer;
    }
};
