#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& cardPoints, int k) {
        int n = (int)cardPoints.size();
        // The cards left behind form one block of this length, whatever the split.
        int block = n - k;
        int total = 0;
        for (int p : cardPoints) total += p;
        int current = 0;
        for (int i = 0; i < block; i++) current += cardPoints[i];
        int cheapest = current;
        for (int right = block; right < n; right++) {
            // The block slides one card on, to cover start..right.
            int start = right - block + 1;
            int entering = cardPoints[right];
            int leaving = cardPoints[start - 1];
            current += entering - leaving;
            cheapest = min(cheapest, current);
        }
        return total - cheapest;
    }
};
