#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int guessMajority(ArrayReader& reader) {
        int n = reader.length();
        int same = 1;
        int other = -1;
        for (int i = 1; i < n; i++) {
            // Three indices that are neither 0 nor i, so the two queries differ only in index 0 versus index i.
            vector<int> trio;
            vector<int> base = i <= 4 ? vector<int>{1, 2, 3, 4} : vector<int>{1, 2, 3};
            for (int j : base) {
                if (j != i) trio.push_back(j);
            }
            vector<int> withRef = trio;
            withRef.push_back(0);
            sort(withRef.begin(), withRef.end());
            vector<int> withI = trio;
            withI.push_back(i);
            sort(withI.begin(), withI.end());
            int a = reader.query(withRef[0], withRef[1], withRef[2], withRef[3]);
            int b = reader.query(withI[0], withI[1], withI[2], withI[3]);
            if (a == b) {
                same++;
            } else if (other < 0) {
                other = i;
            }
        }
        if (2 * same > n) return 0;
        if (2 * (n - same) > n) return other;
        return -1;
    }
};
