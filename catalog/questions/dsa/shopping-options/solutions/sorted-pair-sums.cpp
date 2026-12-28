#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pairSums(const vector<int>& a, const vector<int>& b) {
        vector<int> sums;
        for (int x : a)
            for (int y : b)
                sums.push_back(x + y);
        sort(sums.begin(), sums.end());
        return sums;
    }

    long long countOptions(vector<int>& pants, vector<int>& shirts, vector<int>& shoes, vector<int>& skirts, int budget) {
        vector<int> left = pairSums(pants, shirts);
        vector<int> right = pairSums(shoes, skirts);
        long long ways = 0;
        int j = (int)right.size() - 1;
        for (int first : left) {
            int room = budget - first;
            // Later left sums leave no more room, so a right sum dropped here never fits again.
            while (j >= 0 && right[j] > room) j--;
            if (j < 0) break;
            // right[j] fits, and so does every sum before it.
            int fits = j + 1;
            ways += fits;
        }
        return ways;
    }
};
