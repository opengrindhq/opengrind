#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctSums(int a, int b, int k) {
        set<int> sums;
        for (int countA = 0; countA <= k; countA++) {
            int countB = k - countA;
            int total = countA * a + countB * b;
            sums.insert(total);
        }
        return vector<int>(sums.begin(), sums.end());
    }
};
