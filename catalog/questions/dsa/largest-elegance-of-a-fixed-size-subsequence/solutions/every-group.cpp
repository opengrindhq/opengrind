#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long findMaximumElegance(vector<vector<int>>& items, int k) {
        // Try every group of k items and keep the best elegance. group holds their positions.
        int n = items.size();
        vector<int> group;
        for (int i = 0; i < k; i++) group.push_back(i);
        long long best = 0;
        do {
            long long profit = 0;
            unordered_set<int> covered;
            for (int i : group) {
                profit += items[i][0];
                covered.insert(items[i][1]);
            }
            long long categories = covered.size();
            long long elegance = profit + categories * categories;
            best = max(best, elegance);
        } while (nextGroup(group, n));
        return best;
    }

private:
    // Moves group on to the next choice of k positions, or returns false after the last one.
    bool nextGroup(vector<int>& group, int n) {
        int k = group.size();
        int i = k - 1;
        while (i >= 0 && group[i] == n - k + i) i--;
        if (i < 0) return false;
        group[i]++;
        for (int j = i + 1; j < k; j++) group[j] = group[j - 1] + 1;
        return true;
    }
};
