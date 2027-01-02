#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long getMaxFunctionValue(vector<int>& receiver, long long k) {
        int n = receiver.size();
        long long holders = k + 1;
        vector<int> jump(receiver.begin(), receiver.end());
        vector<long long> span(n);
        vector<int> pos(n);
        vector<long long> score(n, 0);
        for (int v = 0; v < n; v++) {
            span[v] = v;
            pos[v] = v;
        }
        for (int bit = 0; (holders >> bit) > 0; bit++) {
            long long digit = (holders >> bit) & 1;
            if (digit == 1) {
                for (int s = 0; s < n; s++) {
                    score[s] += span[pos[s]];
                    pos[s] = jump[pos[s]];
                }
            }
            if ((holders >> (bit + 1)) > 0) {
                vector<long long> nextSpan(n);
                vector<int> nextJump(n);
                for (int u = 0; u < n; u++) {
                    nextSpan[u] = span[u] + span[jump[u]];
                    nextJump[u] = jump[jump[u]];
                }
                span.swap(nextSpan);
                jump.swap(nextJump);
            }
        }
        return *max_element(score.begin(), score.end());
    }
};
