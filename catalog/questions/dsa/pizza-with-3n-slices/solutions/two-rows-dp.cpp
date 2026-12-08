#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSizeSlices(vector<int>& slices) {
        const long long NEG = -(1LL << 60);
        int picks = slices.size() / 3;
        auto bestRow = [&](const vector<int>& values) -> long long {
            int len = values.size();
            vector<vector<long long>> best(len + 1, vector<long long>(picks + 1, NEG));
            for (int i = 0; i <= len; i++) best[i][0] = 0;
            for (int i = 1; i <= len; i++) {
                for (int j = 1; j <= picks; j++) {
                    long long skip = best[i - 1][j];
                    long long take = best[max(i - 2, 0)][j - 1] + values[i - 1];
                    best[i][j] = max(skip, take);
                }
            }
            return best[len][picks];
        };
        vector<int> withoutLast(slices.begin(), slices.end() - 1);
        vector<int> withoutFirst(slices.begin() + 1, slices.end());
        return (int)max(bestRow(withoutLast), bestRow(withoutFirst));
    }
};
